namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// Genera códigos automáticos con el formato PREFIJO-0001 (prefijo + número
    /// correlativo con ceros adelante). Busca el mayor número ya usado para ese
    /// prefijo y le suma 1, de modo que el código es único y no hay que tipearlo.
    /// </summary>
    public static class GeneradorCodigo
    {
        public static string Siguiente(string prefijo, IEnumerable<string> codigosExistentes)
        {
            int maximo = 0;
            string inicio = prefijo + "-";

            foreach (var codigo in codigosExistentes)
            {
                if (string.IsNullOrEmpty(codigo) || !codigo.StartsWith(inicio))
                    continue;

                if (int.TryParse(codigo.Substring(inicio.Length), out int numero) && numero > maximo)
                    maximo = numero;
            }

            return $"{prefijo}-{maximo + 1:D4}";
        }
    }
}
