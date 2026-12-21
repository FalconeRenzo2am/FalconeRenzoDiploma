using System.IO;
using System.Text.Json;
using GestionMaterialesConstruccion.Datos;
using Microsoft.Data.SqlClient;

namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// Copia de seguridad de los datos (requerimiento pedido por la cátedra).
    ///
    /// Es un backup LÓGICO y SELECTIVO hecho desde la propia aplicación: el usuario
    /// elige qué gestiones respaldar (o todas), y se exporta el contenido de las
    /// tablas de esas gestiones a un archivo .json cuyo nombre lleva la fecha y hora
    /// de la copia (cada copia genera un archivo nuevo, no se reescribe el anterior).
    ///
    /// La restauración vuelve a cargar en la base los datos del archivo elegido,
    /// reemplazando las gestiones incluidas y respetando el orden de las relaciones
    /// (claves foráneas). Todo dentro de una transacción: si algo falla, no queda la
    /// base a medias.
    /// </summary>
    public class BackupControladora
    {
        /// <summary>
        /// Gestiones que se pueden respaldar y las tablas que abarca cada una.
        /// </summary>
        private static readonly (string Nombre, string[] Tablas)[] Gestiones =
        {
            ("Proveedores",      new[] { "Proveedores" }),
            ("Materiales",       new[] { "Materiales" }),
            ("Compras",          new[] { "Compras", "DetallesCompra" }),
            ("Clientes",         new[] { "Clientes" }),

            ("Ventas",           new[] { "Ventas", "DetallesVenta" }),
            ("Empleados",        new[] { "Empleados" }),
            ("Roles y Permisos", new[] { "Roles", "Permisos", "RolPermiso" }),
        };

        /// <summary>
        /// Orden para INSERTAR (padres antes que hijos). Para BORRAR se usa el orden inverso.
        /// </summary>
        private static readonly string[] OrdenInsercion =
        {
            "Proveedores", "Materiales", "Clientes", "Permisos", "Roles",
            "Empleados", "Compras", "Ventas", "DetallesCompra", "DetallesVenta", "RolPermiso"
        };

        // ------------------------- Carpeta asignada (configurable) -------------------------

        private static string CarpetaConfig => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GestionMaterialesConstruccion");

        private static string ArchivoConfig => Path.Combine(CarpetaConfig, "backup_config.txt");

        private static string CarpetaPorDefecto => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "GestionMaterialesConstruccion", "Backups");

        public string ObtenerCarpetaAsignada()
        {
            try
            {
                if (File.Exists(ArchivoConfig))
                {
                    string carpeta = File.ReadAllText(ArchivoConfig).Trim();
                    if (!string.IsNullOrWhiteSpace(carpeta))
                        return carpeta;
                }
            }
            catch
            {
                // Config dañada: se ignora y se usa la carpeta por defecto.
            }
            return CarpetaPorDefecto;
        }

        public void AsignarCarpeta(string carpeta)
        {
            if (string.IsNullOrWhiteSpace(carpeta))
                throw new ArgumentException("Debe indicar una carpeta válida.");

            Directory.CreateDirectory(CarpetaConfig);
            File.WriteAllText(ArchivoConfig, carpeta.Trim());
        }

        /// <summary>Nombres de las gestiones disponibles para respaldar (para la pantalla).</summary>
        public List<string> ObtenerGestionesDisponibles() => Gestiones.Select(g => g.Nombre).ToList();

        // ------------------------------- Crear copia -------------------------------

        /// <summary>
        /// Crea una copia de las gestiones indicadas en un archivo nuevo (con fecha y hora)
        /// dentro de la carpeta asignada. Devuelve la ruta del archivo generado.
        /// </summary>
        public string CrearCopia(IEnumerable<string> gestionesSeleccionadas)
        {
            var seleccionadas = (gestionesSeleccionadas ?? Enumerable.Empty<string>()).ToList();
            if (seleccionadas.Count == 0)
                throw new InvalidOperationException("Debe seleccionar al menos una gestión para respaldar.");

            // Tablas a exportar según las gestiones elegidas (sin repetir).
            var tablas = Gestiones
                .Where(g => seleccionadas.Contains(g.Nombre))
                .SelectMany(g => g.Tablas)
                .Distinct()
                .ToList();

            var contenido = new Dictionary<string, TablaBackup>();

            using (var conexion = new SqlConnection(AppDbContext.CadenaConexion))
            {
                conexion.Open();
                foreach (var tabla in tablas)
                    contenido[tabla] = LeerTabla(conexion, tabla);
            }

            var archivo = new ArchivoBackup
            {
                Fecha = DateTime.Now,
                Gestiones = seleccionadas,
                Tablas = contenido
            };

            string carpeta = ObtenerCarpetaAsignada();
            Directory.CreateDirectory(carpeta);
            string nombre = $"Backup_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
            string ruta = Path.Combine(carpeta, nombre);

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(ruta, JsonSerializer.Serialize(archivo, opciones));

            return ruta;
        }

        /// <summary>Crea una copia de TODAS las gestiones.</summary>
        public string CrearCopiaTodas() => CrearCopia(ObtenerGestionesDisponibles());

        private static TablaBackup LeerTabla(SqlConnection conexion, string tabla)
        {
            var resultado = new TablaBackup();

            using var comando = conexion.CreateCommand();
            comando.CommandText = $"SELECT * FROM [{tabla}]";
            using var lector = comando.ExecuteReader();

            for (int i = 0; i < lector.FieldCount; i++)
                resultado.Columnas.Add(lector.GetName(i));

            while (lector.Read())
            {
                var fila = new List<object>();
                for (int i = 0; i < lector.FieldCount; i++)
                {
                    object valor = lector.GetValue(i);
                    fila.Add(valor is DBNull ? null : valor);
                }
                resultado.Filas.Add(fila);
            }

            return resultado;
        }

        // ------------------------------- Restaurar -------------------------------

        /// <summary>
        /// Restaura en la base los datos del archivo de copia indicado. Reemplaza el
        /// contenido de las tablas incluidas en el archivo, respetando el orden de las
        /// relaciones. Todo en una transacción.
        /// </summary>
        public void RestaurarCopia(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
                throw new FileNotFoundException("No se encontró el archivo de copia de seguridad.", rutaArchivo);

            using var documento = JsonDocument.Parse(File.ReadAllText(rutaArchivo));
            if (!documento.RootElement.TryGetProperty("Tablas", out var tablasJson))
                throw new InvalidOperationException("El archivo seleccionado no es una copia de seguridad válida.");

            // Qué tablas trae el archivo.
            var tablasPresentes = new HashSet<string>();
            foreach (var prop in tablasJson.EnumerateObject())
                tablasPresentes.Add(prop.Name);

            SqlConnection.ClearAllPools();
            using var conexion = new SqlConnection(AppDbContext.CadenaConexion);
            conexion.Open();
            using var transaccion = conexion.BeginTransaction();

            try
            {
                // Desactivar temporalmente las restricciones de clave foránea de todas las
                // tablas, para poder borrar e insertar en cualquier orden y restaurar también
                // copias parciales sin que una relación bloquee la operación.
                foreach (var tabla in OrdenInsercion)
                    EjecutarSql(conexion, transaccion, $"ALTER TABLE [{tabla}] NOCHECK CONSTRAINT ALL;");

                // Borrar el contenido de las tablas incluidas en la copia (hijos primero).
                foreach (var tabla in OrdenInsercion.Reverse())
                {
                    if (!tablasPresentes.Contains(tabla)) continue;
                    EjecutarSql(conexion, transaccion, $"DELETE FROM [{tabla}];");
                }

                // Reinsertar los datos de la copia (padres primero).
                foreach (var tabla in OrdenInsercion)
                {
                    if (!tablasPresentes.Contains(tabla)) continue;
                    InsertarTabla(conexion, transaccion, tabla, tablasJson.GetProperty(tabla));
                }

                // Reactivar las restricciones de clave foránea.
                foreach (var tabla in OrdenInsercion)
                    EjecutarSql(conexion, transaccion, $"ALTER TABLE [{tabla}] CHECK CONSTRAINT ALL;");

                transaccion.Commit();
            }
            catch (Exception ex)
            {
                transaccion.Rollback();
                try
                {
                    System.IO.File.AppendAllText(
                        System.IO.Path.Combine(AppContext.BaseDirectory, "restore_error.txt"),
                        DateTime.Now + "\r\n" + ex + "\r\n\r\n");
                }
                catch { /* el log es solo para diagnóstico */ }
                throw;
            }
        }

        private static void InsertarTabla(SqlConnection conexion, SqlTransaction transaccion, string tabla, JsonElement tablaJson)
        {
            var columnas = tablaJson.GetProperty("Columnas").EnumerateArray().Select(c => c.GetString()).ToList();
            var filas = tablaJson.GetProperty("Filas");

            if (columnas.Count == 0) return;

            // Solo las tablas con columna Id autogenerada necesitan IDENTITY_INSERT.
            bool tieneIdentity = columnas.Contains("Id");

            if (tieneIdentity)
                EjecutarSql(conexion, transaccion, $"SET IDENTITY_INSERT [{tabla}] ON;");

            try
            {
                string listaColumnas = string.Join(", ", columnas.Select(c => $"[{c}]"));
                string listaParametros = string.Join(", ", columnas.Select((_, i) => "@p" + i));

                foreach (var fila in filas.EnumerateArray())
                {
                    var valores = fila.EnumerateArray().ToList();

                    using var comando = conexion.CreateCommand();
                    comando.Transaction = transaccion;
                    comando.CommandText = $"INSERT INTO [{tabla}] ({listaColumnas}) VALUES ({listaParametros});";

                    for (int i = 0; i < columnas.Count; i++)
                        comando.Parameters.AddWithValue("@p" + i, ConvertirValor(valores[i]));

                    comando.ExecuteNonQuery();
                }
            }
            finally
            {
                if (tieneIdentity)
                    EjecutarSql(conexion, transaccion, $"SET IDENTITY_INSERT [{tabla}] OFF;");
            }
        }

        private static object ConvertirValor(JsonElement elemento) => elemento.ValueKind switch
        {
            JsonValueKind.Null => DBNull.Value,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Number => elemento.GetDecimal(),
            JsonValueKind.String => (object)elemento.GetString(),
            _ => elemento.GetRawText()
        };

        private static void EjecutarSql(SqlConnection conexion, SqlTransaction transaccion, string sql)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = sql;
            comando.ExecuteNonQuery();
        }

        // ------------------------------- Modelos del archivo -------------------------------

        private class ArchivoBackup
        {
            public DateTime Fecha { get; set; }
            public List<string> Gestiones { get; set; } = new();
            public Dictionary<string, TablaBackup> Tablas { get; set; } = new();
        }

        private class TablaBackup
        {
            public List<string> Columnas { get; set; } = new();
            public List<List<object>> Filas { get; set; } = new();
        }
    }
}
