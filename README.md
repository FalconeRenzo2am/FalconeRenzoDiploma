# Gestión de Materiales de Construcción (Falcone SA)

Aplicación de escritorio en C# (WinForms, .NET 8) para el TP de Ingeniería de
Software, basada en la documentación entregada (alcance, casos de uso, modelo
de dominio, diagramas de secuencia y clases, y prototipos de interfaz).

## Requerimientos implementados (1ra iteración)

- **R01** Gestionar Proveedores (alta, baja, modificación)
- **R02** Gestionar Materiales (alta, baja, modificación, control de stock)
- **R03** Gestionar Compras y su Detalle de Compra (requerimiento "CORE": cada
  línea de detalle repone stock del material comprado y recalcula el precio
  total de la compra)
- **R04** Registrar Empleados
- **R05** Iniciar sesión (email + contraseña) con verificación de permisos

Además:
- **Roles configurables**: desde "Gestionar Empleados" se accede a "Crear Rol"
  para crear/editar roles, eligiendo a qué pantallas da acceso cada uno
  (tildando permisos) y qué empleados lo tienen asignado. El menú principal
  habilita o deshabilita cada botón según los permisos del rol logueado.
- **Reportes y Gráficos**: pantalla estilo dashboard con indicadores (KPIs) y
  reportes/gráficos dibujados a mano con GDI+ (sin librerías externas).
- **Patrón Singleton**: el acceso a la base de datos pasa por una única
  instancia (`Datos/ConexionBD`).

## Requerimientos implementados (2da iteración)

- **R06** Gestionar Clientes (alta, baja, modificación), análogo a la gestión
  de Proveedores.
- **R07** Gestionar Ventas y su Detalle de Venta (requerimiento "CORE" de esta
  iteración): cada línea de detalle **descuenta** stock del material vendido
  (regla inversa a la de Compras) y **no permite vender más unidades de las que
  hay en stock**; el precio total de la venta se recalcula como la suma de sus
  detalles. Al eliminar o modificar una venta/detalle, el stock se devuelve.
- **R08** Reportes de Ventas: se suman al dashboard KPIs de ventas (vendido
  histórico, vendido del mes, cantidad de clientes y de ventas) y los reportes
  "Ventas por Cliente", "Ventas por Mes" y "Materiales más Vendidos".
- **Copia de Seguridad** (pedido por la cátedra): nueva pantalla "Copias de
  Seguridad" que permite **elegir qué gestiones respaldar** (Proveedores,
  Materiales, Compras, Clientes, Ventas, Empleados, Roles y Permisos) o
  **copiar todas**. Cada copia genera un **archivo nuevo con fecha y hora**
  (`Backup_AAAA-MM-DD_HH-mm-ss.json`) en una **carpeta asignada** configurable
  desde la app, sin reescribir las copias anteriores. También permite
  **restaurar** la base a partir de una copia existente, respetando el orden de
  las relaciones (claves foráneas) y dentro de una transacción. Es un backup
  lógico/selectivo (exporta los datos de las tablas elegidas), por eso puede
  elegirse gestión por gestión, a diferencia del `BACKUP DATABASE` nativo que
  copia toda la base de una.

Nuevos permisos del sistema: `GestionClientes`, `GestionVentas` y
`GestionBackup` (el rol Administrador los tiene todos; el rol Empleado tiene
Clientes y Ventas, pero no Backup).

## Arquitectura

El proyecto sigue la arquitectura en capas reflejada en los diagramas de
secuencia de la documentación (Interfaz → Controladora → Entidad):

- `Modelos/` – Entidades del dominio (Persona, Empleado, Proveedor, Material,
  Compra, DetalleCompra, Cliente, Venta, DetalleVenta, Rol, Permiso,
  ReporteItem, IndicadoresDashboard).
- `Datos/` – `AppDbContext` (Entity Framework Core, persistencia en SQL
  Server LocalDB) y `ConexionBD` (Singleton: punto único de acceso a la base).
- `Controladoras/` – Lógica de negocio y validaciones de cada requerimiento
  (incluye `ClienteControladora`, `VentaControladora` y `BackupControladora`).
- `Formularios/` – Interfaz de usuario (Windows Forms), un formulario por cada
  requerimiento (incluye `FrmClientes`, `FrmVentas`, `FrmDetalleVenta` y
  `FrmBackup`).

## Cómo ejecutar en Visual Studio 2022

1. Instalar la carga de trabajo **".NET desktop development"** (incluye
   Windows Forms) y tener **SQL Server LocalDB** instalado.
2. Abrir `GestionMaterialesConstruccion.sln` con Visual Studio 2022.
3. Compilar el proyecto (restaura automáticamente los paquetes NuGet de
   Entity Framework Core al compilar; el módulo de backup usa
   `Microsoft.Data.SqlClient`, que ya viene con EF Core, no hay que agregar
   nada).
4. Ejecutar (F5). Al iniciar, la aplicación crea automáticamente la base de
   datos `GestionMaterialesConstruccionDB_v7` en `(localdb)\mssqllocaldb` si
   no existe, junto con los roles, permisos y un usuario administrador de
   prueba:
   - **Email:** `admin@falconesa.com`
   - **Contraseña:** `admin123`

## Notas

- La cadena de conexión y el nombre de la base están definidos en
  `Datos/AppDbContext.cs`. Cada vez que el modelo de datos cambia de forma
  incompatible con lo ya creado por `EnsureCreated()`, se incrementa la versión
  del nombre de la base (de ahí `...DB_v7`) para que se regenere de cero con el
  esquema más reciente, sin borrar nada a mano.
- El esquema de la base (tablas, claves primarias y foráneas) se genera
  automáticamente a partir de las entidades mediante `Database.EnsureCreated()`.
- El stock (`Cantidad`) de un material no se carga ni edita a mano: arranca en
  0, **sube** al confirmar líneas de Detalle de Compra y **baja** al confirmar
  líneas de Detalle de Venta (y se revierte al eliminarlas).
- Las copias de seguridad se guardan por defecto en
  `Mis Documentos\GestionMaterialesConstruccion\Backups`; esa carpeta se puede
  cambiar desde la pantalla "Copias de Seguridad".
