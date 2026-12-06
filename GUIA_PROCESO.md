# Guía de Proceso y Arquitectura de Referencia (`SistemaAquaFresh_1.0.0`)

Documento generado como referencia arquitectónica para migrar **ProyectoFacturaMarket** a una solución multicapa de Visual Studio con 5 proyectos independientes (`.csproj`), basado en el análisis del proyecto `SistemaAquaFresh_1.0.0`.

---

## 1. Objetivo del Proyecto de Referencia

**SistemaAquaFresh_1.0.0** es un sistema de gestión comercial para una distribuidora de agua (`AguaDistribuidora`), desarrollado sobre **.NET Framework 4.7.2** en C# con SQL Server. Resuelve dos canales de presentación que comparten la misma lógica de negocio y acceso a datos:

- **Aplicación de Escritorio** (`SistemaAquaFresh_1.0.00`, Windows Forms): gestión operativa diaria, facturación, inventario, control de envases, kardex, seguridad y reportes RDLC.
- **Aplicación Web** (`SistemaAquaFresh_Web`, ASP.NET Web Forms): versión web con los mismos módulos de negocio (Seguridad, Facturación, Inventario y Reportes) consumiendo las mismas bibliotecas de clases (`Controlador` y `Entidades`).

Módulos cubiertos por el dominio:
1. **Seguridad**: autenticación (`Usuario`), registro de usuarios y menú principal por sesión.
2. **Facturación**: `Cliente`, `Sector`, `Venta`, `DetalleVenta` y vistas combinadas (`VentaCompletaVista`, `DetalleVentaVista`).
3. **Inventario**: `Categoria`, `Producto`, `Kardex` y `ControladorEnvase`.

---

## 2. Arquitectura y Flujo de Datos entre Capas

La solución (`SistemaAquaFresh_1.0.0.slnx`) agrupa **5 proyectos independientes (`.csproj`)**, organizados por responsabilidad y subcarpetas de módulo (`Facturacion`, `Inventario`, `Seguridad`):

```text
+-------------------------------+       +-------------------------------+
|  UI Escritorio (WinForms)     |       |  UI Web (ASP.NET Web Forms)   |
|  SistemaAquaFresh_1.0.00      |       |  SistemaAquaFresh_Web         |
+---------------+---------------+       +---------------+---------------+
                |                                       |
                +-------------------+-------------------+
                                    |  (envía/recibe objetos de Entidades)
                                    v
                    +-------------------------------+
                    |  Controlador (Lógica Negocio) |
                    |  *LN.cs + ControladorExcep.   |
                    +---------------+---------------+
                                    |  (delega persistencia y mapea)
                                    v
                    +-------------------------------+
                    |  Datos (Acceso a Datos)       |
                    |  *CD.cs + DatosExcepciones    |
                    |  LINQ to SQL (.dbml) / ADO.NET|
                    +---------------+---------------+
                                    |
                                    v
                    +-------------------------------+
                    |  SQL Server (Base de Datos)   |
                    +-------------------------------+

   [ Entidades ] ---> Proyecto transversal (DTOs/Modelos puros + ClasesPersonalizadas)
                      referenciado por Datos, Controlador, Escritorio y Web.
```

### Cómo viajan los datos paso a paso (ejemplo: `Producto` / `Usuario`)

1. **Presentación (WinForms o Web Forms)**:
   - Captura datos del formulario (ej. `frmAdminProducto.cs` o `frmAdminProducto.aspx.cs`).
   - Instancia una clase de entidad (`Entidades.Inventario.Producto`) y llama a un método del controlador (`ProductoLN.CreateProducto(...)`, `ProductoLN.ShowProductoFiltro(...)`).
   - Nunca escribe consultas SQL ni manipula conexiones directamente.
2. **Controlador / Lógica de Negocio (`Controlador`)**:
   - Clases con sufijo **`LN`** (Lógica de Negocio): `ProductoLN`, `UsuarioLN`, `VentaLN`, `ClienteLN`, `CategoriaLN`, `KardexLN`, etc.
   - Valida reglas de negocio (campos obligatorios, duplicados, usuario activo).
   - Llama a los métodos de la capa `Datos` (`*CD`), convierte los tipos de datos devueltos por BD a objetos de `Entidades` y envuelve errores en `ControladorExcepciones`.
3. **Datos (`Datos`)**:
   - Clases con sufijo **`CD`** (Capa de Datos): `ProductoCD`, `UsuarioCD`, `VentaCD`, etc.
   - Ejecuta procedimientos almacenados mediante LINQ to SQL (`Aguadistribuidora.dbml` -> `AguadistribuidoraDataContext`) o consultas parametrizadas ADO.NET (`SqlConnection` / `SqlCommand` en `UsuarioCD`).
   - Envuelve errores técnicos en `DatosExcepciones`.
4. **Entidades (`Entidades`)**:
   - Clases POCO agrupadas por módulo (`Entidades.Facturacion`, `Entidades.Inventario`, `Entidades.Seguridad`) más `ClasesPersonalizadas` (DTOs de solo lectura para grillas/reportes como `VentaCompletaVista`).
   - No tiene dependencias hacia ninguna otra capa del proyecto.

---

## 3. Decisiones Clave: Qué Funciona Bien y Qué Errores Evitar

### Patrones y prácticas que funcionan bien en AquaFresh
- **Separación física en 5 `.csproj`**: obliga al compilador a respetar límites de compilación y permite reutilizar `Entidades`, `Datos` y `Controlador` desde Escritorio y Web sin duplicar código.
- **Convención de nombres clara por capa**:
  - Entidades: `Producto`, `Cliente`, `Usuario` (sustantivos limpios).
  - Datos: sufijo `CD` (o `BD`/`DAL`) — ej. `ProductoCD`.
  - Controlador: sufijo `LN` (o `CN`/`BLL`) — ej. `ProductoLN`.
- **Excepciones propias por capa**: `DatosExcepciones` en `Datos` y `ControladorExcepciones` en `Controlador` permiten distinguir fallos de BD vs. reglas de negocio sin filtrar detalles internos a la UI.
- **DTOs dedicados (`ClasesPersonalizadas`)**: objetos pensados para mostrar JOINs en grillas y reportes (`VentaCompletaVista`, `DetalleVentaVista`), evitando acoplar el `DataGridView` o `GridView` a tipos generados por la BD.
- **Validación en propiedades de Entidades**: constructores sobrecargados (sin ID para inserción, con ID para lectura desde BD) y validaciones básicas de integridad.
- **`.gitignore` completo de Visual Studio**: excluye `bin/`, `obj/`, `.vs/`, `packages/` y archivos temporales de usuario.

### Errores y anti-patrones detectados en AquaFresh (A EVITAR en FacturaMarket)
1. **Romper el grafo de dependencias entre proyectos (crítico)**:
   - En AquaFresh, `SistemaAquaFresh_Web.csproj` referencia a `Controlador`, `Datos`, `Entidades` **y además a `SistemaAquaFresh_1.0.00` (el proyecto de Escritorio)**.
   - Asimismo, `SistemaAquaFresh_1.0.00.csproj` referencia directamente a `Datos`.
   - **Regla estricta para FacturaMarket**:
     - `Entidades` -> sin referencias a otras capas.
     - `Datos` -> solo referencia a `Entidades`.
     - `Controlador` -> referencia a `Datos` y `Entidades`.
     - `App Escritorio` y `App Web` -> solo referencia a `Controlador` y `Entidades` (NUNCA a `Datos` ni entre sí). Esto previene acoplamiento indebido y referencias circulares.
2. **Referencias circulares**: nunca permitir que `Datos` referencie a `Controlador`, ni que `Entidades` referencie a `Datos` o `Controlador`.
3. **Dependencias innecesarias de UI en librerías de clases**:
   - En AquaFresh, `Entidades`, `Datos` y `Controlador` incluían referencias a `System.Windows.Forms` y hasta `ReportViewer.Winforms` en `Datos`.
   - **Solución**: las bibliotecas de clases (`Entidades`, `Datos`, `Controlador`) deben ser agnósticas de UI para funcionar limpiamente tanto en WinForms como en Web.
4. **Cadenas de conexión inconsistentes y hardcodeadas**:
   - AquaFresh tenía 3 configuraciones distintas: `Datos\App.config` (`INFINTY0NE` / `AguaDistribuidora`), `UsuarioCD.cs` hardcodeado (`Server=.`), y `Web.config` (`localhost` / `AquaFreshDB`).
   - **Solución**: centralizar la conexión del `DataContext` de LINQ to SQL leyendo desde `ConfigurationManager.ConnectionStrings["MinisuperDB"]` (definida en el `App.config` de Escritorio y el `Web.config` de Web, con respaldo controlado al `DataContext` en `Datos\Properties\Settings.settings`).
5. **Lógica de negocio duplicada en la UI y falta de transacciones**:
   - En AquaFresh, tanto `frmAdminProducto.cs` (WinForms) como `frmAdminProducto.aspx.cs` (Web) duplicaban validaciones de duplicados y creaban el `Kardex` inicial desde el formulario en lugar de hacerlo dentro de `ProductoLN` con una transacción.
   - **Solución**: mantener la lógica de negocio y cálculos (ej. IVA 15%, subtotales, validaciones de stock, registro de factura) en `Controlador`, y las operaciones atómicas (mediante `TransactionScope` o `DataContext.Transaction` en LINQ to SQL) en `Datos`.
6. **Contraseñas y seguridad**:
   - AquaFresh guarda/compara contraseñas directamente en `UsuarioCD` aunque tiene columnas `ContrasenaHash`/`Salt`. En FacturaMarket se debe documentar claramente si se mantiene compatibilidad académica con `MinisuperDB.sql` (`admin`/`admin123`) o si se migra a hash en una etapa posterior.
7. **Sesión estática compartida (`SesionUsuario`) en Web**:
   - En Escritorio una clase `static` funciona porque hay un usuario por proceso, pero **en Web (`ASP.NET`) un campo `static` se comparte entre todos los usuarios conectados al servidor**.
   - **Solución**: en la app Web usar `HttpContext.Current.Session["UsuarioSesion"]` (como sí hizo `SistemaAquaFresh_Web/Seguridad/frmLogin.aspx.cs`), nunca una clase estática global de sesión.

---

## 4. Dependencias y Configuración en AquaFresh

### Proyectos y referencias reales observadas vs. arquitectura objetivo

| Proyecto en AquaFresh | Tipo (`OutputType`) | Framework | Referencias en AquaFresh | Referencias recomendadas (FacturaMarket) |
|---|---|---|---|---|
| `Entidades` | `Library` | `.NET Framework 4.7.2` | Ninguna | Ninguna |
| `Datos` | `Library` | `.NET Framework 4.7.2` | `Entidades` | `Entidades` |
| `Controlador` | `Library` | `.NET Framework 4.7.2` | `Datos`, `Entidades` | `Datos`, `Entidades` |
| `SistemaAquaFresh_1.0.00` | `WinExe` (WinForms) | `.NET Framework 4.7.2` | `Controlador`, `Datos` *(evitar)*, `Entidades` | `Controlador`, `Entidades` |
| `SistemaAquaFresh_Web` | `Library` (ASP.NET Web Forms) | `.NET Framework 4.7.2` | `Controlador`, `Datos` *(evitar)*, `Entidades`, `Desktop` *(evitar)* | `Controlador`, `Entidades` |

### Paquetes NuGet utilizados en AquaFresh
- **Acceso a datos / Tipos SQL**:
  - `System.Data.Linq` (ensamblado del framework para `.dbml`) y `System.Data.SqlClient` (en `UsuarioCD`).
  - `Microsoft.SqlServer.Types` (versiones `170.1000.7` / `14.0.314.76` — incluso con conflicto de versiones entre `Datos` y `Web` que obligó a `bindingRedirect`).
- **Reportes**: `Microsoft.ReportingServices.ReportViewerControl.Winforms` y `.WebForms` (`150.1652.0`).
- **Web (ASP.NET Web Forms)**: `bootstrap` (`5.2.3`), `jQuery` (`3.7.0`), `Microsoft.AspNet.FriendlyUrls`, `Microsoft.AspNet.Web.Optimization`, `Newtonsoft.Json` (`13.0.3`), `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` (`2.0.1`).
- **En ProyectoFacturaMarket (acceso a datos con LINQ to SQL y procedimientos `dbo.SP_*`)**:
  - La capa `Datos` usará **LINQ to SQL** (`System.Data.Linq` del framework + archivo `MinisuperDB.dbml` y `MinisuperDBDataContext`), **sin ADO.NET manual (`SqlConnection`/`SqlCommand`)**.
  - Todas las operaciones CRUD y consultas sobre las 7 tablas se ejecutan mediante **Procedimientos Almacenados con prefijo `dbo.SP_`** (a diferencia de `CP_` en AquaFresh), siguiendo el mismo estilo T-SQL (`CREATE OR ALTER PROCEDURE`, `SET NOCOUNT ON`, filtros con `@Filtro = NULL` y `SCOPE_IDENTITY()` en inserciones), mapeados como métodos `[Function(Name="dbo.SP_...")]` en `MinisuperDBDataContext`.
  - `Datos` referenciará únicamente a `Entidades`, `System.Data.Linq`, `System.Configuration` y `System.Transactions` (ensamblados nativos de `.NET Framework 4.7.2`, sin paquetes NuGet adicionales).
  - Para operaciones multi-tabla atómicas (como `RegistrarFactura`: `SP_ObtenerSiguienteNumeroFactura`, `SP_InsertarFactura`, `SP_DescontarStockProducto` y `SP_InsertarDetalleFactura`), se utiliza `TransactionScope` envolviendo el `MinisuperDBDataContext`.

### Cadenas de conexión
- En aplicaciones multicapa .NET Framework, **el archivo de configuración activo en tiempo de ejecución siempre es el del proyecto de inicio** (`App.config` en Escritorio y `Web.config` en Web).
- Por ello, el `MinisuperDBDataContext` en `Datos` leerá `ConfigurationManager.ConnectionStrings["MinisuperDB"]` (con respaldo a `Datos.Properties.Settings.MinisuperDBConnectionString`), y la etiqueta `<connectionStrings>` con clave `MinisuperDB` se declarará tanto en el `App.config` de Escritorio como en el `Web.config` del proyecto Web.



---

## 5. Flujo de Acceso y Control de Roles en Web vs. Escritorio (`FacturaMarket`)

- **Aplicación de Escritorio (`ProyectoFacturaMarket` - WinForms)**:
  - Mantiene **inicio de sesión obligatorio** (`Seguridad\Form1.cs`) orientado al personal interno del minimarket (`Administrador` y `Cajero`), controlando el acceso a módulos desde `Principal.cs` a través de `Controlador`.
- **Aplicación Web (`ProyectoFacturaMarket_Web` - ASP.NET Web Forms)**:
  - **Catálogo público inicial (`Default.aspx`)**: cualquier visitante puede explorar productos, buscar, filtrar por categoría, ver stock e imágenes locales (`Content/img/productos/`) y agregar productos a su carrito sin iniciar sesión obligatoriamente.
  - **Mi cuenta (`Seguridad\Login.aspx` y `Seguridad\Registro.aspx`)**: permite iniciar sesión o crear una nueva cuenta con rol `"Cliente"` invocando `UsuarioLN.RegistrarUsuario` (`dbo.SP_InsertarUsuario`) y vinculando su ficha en `dbo.Cliente` (`dbo.SP_InsertarCliente`).
  - **Control de roles estricto en UI y Code-Behind**:
    - **Visitante / Rol `Cliente`**: acceso únicamente al catálogo (`Default.aspx`), carrito/compra (`Facturacion\Facturacion.aspx`) y `Mi cuenta`. No ve menús administrativos y cualquier intento directo por URL a `Inventario\Categorias.aspx`, `Inventario\Productos.aspx` o `Inventario\Inventario.aspx` redirige a `Default.aspx` en `Page_Init`.
    - **Rol `Administrador`**: habilita los módulos administrativos (`Inventario`, `Productos`, `Categorías`) y el historial reciente de facturas.
  - **Codificación UTF-8**: `Web.config` define `<globalization fileEncoding="utf-8" requestEncoding="utf-8" responseEncoding="utf-8" ... />` para evitar caracteres rotos (`Ã³`, `Ã±`, etc.) en Windows/IIS Express.
