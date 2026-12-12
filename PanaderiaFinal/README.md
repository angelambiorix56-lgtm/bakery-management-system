# Sistema de Gestión para Panadería

**Autor:** Angel Liriano
**Proyecto final de Programación Orientada a Objetos**
Basado en el proyecto asignado "Registro de Productos para Panadería", ampliado a un sistema formal con base de datos, capas separadas y arquitectura distribuida.

## 1. ¿Qué hace?

Permite administrar una panadería:

- **Productos** (Pan, Bizcocho, Bebida): agregar, buscar por nombre, categoría, tipo o rango de precio, modificar, eliminar y listar.
- **Categorías** y **Clientes**: agregar, modificar, eliminar y listar.
- **Ventas**: armar una venta, ver el total con descuentos e impuestos, registrarla (descuenta el stock) y consultar el historial por fechas.

## 2. Arquitectura

El sistema se divide en **capas** (cada una en su propio proyecto) y en **dos programas que corren por separado** (arquitectura distribuida): una API (servidor) y una aplicación de escritorio (cliente) que se hablan por HTTP.

```
 COMPUTADORA A (cliente)                     COMPUTADORA B (servidor)
┌─────────────────────────┐   HTTP + JSON   ┌───────────────────────────────────────┐
│ Panaderia.Escritorio    │ ──────────────► │ Panaderia.Api          (controladores) │
│ Windows Forms           │ ◄────────────── │ Panaderia.Negocio      (reglas)        │
│ (capa de presentación)  │                 │ Panaderia.Datos        (SQL)           │──► SQL Server
└─────────────────────────┘                 │ Panaderia.Entidades    (clases POO)    │
        usa solo                            │ Panaderia.Compartido   (DTO)           │
 Panaderia.Compartido (DTO)                 └───────────────────────────────────────┘
```

| Proyecto | Capa | Qué contiene |
|---|---|---|
| `Panaderia.Compartido` | Contrato | DTO: objetos simples que viajan en JSON entre cliente y servidor |
| `Panaderia.Entidades` | Dominio | Clases del negocio: `Entidad` y `Producto` (abstractas), `Pan`, `Bizcocho`, `Bebida`, `Categoria`, `Cliente`, `Venta`, `Precio`, fábrica |
| `Panaderia.Datos` | Acceso a datos | `ConexionBD` (único lugar con SQL Server) y los repositorios |
| `Panaderia.Negocio` | Negocio | Servicios con las reglas (validaciones, stock, totales) y el convertidor entidad ↔ DTO |
| `Panaderia.Api` | Servicio | Controladores ASP.NET Core que exponen la API REST |
| `Panaderia.Escritorio` | Presentación | Formularios de Windows Forms (cada uno con su `.Designer.cs`, que se abren en el diseñador de Visual Studio) y `ApiCliente` (HTTP) |

Regla de las capas: cada una solo conoce a la de abajo. El cliente de escritorio **nunca** toca la base de datos.

## 3. Requisitos

- Visual Studio con las cargas de trabajo **Desarrollo de escritorio con .NET** y **ASP.NET y desarrollo web**, y el SDK de **.NET 10**.
- **SQL Server** (Express sirve) y SQL Server Management Studio.
- Conexión a internet la primera vez (se descarga el paquete `Microsoft.Data.SqlClient`).

## 4. Cómo ejecutarlo

1. **Crear la base de datos.** Abrir `BaseDeDatos/script.sql` en SQL Server Management Studio y ejecutarlo completo (F5). Crea `PanaderiaFinalDB`, las tablas, los índices y datos de prueba.
2. **Poner el nombre de su servidor SQL.** Abrir `Panaderia.Api/appsettings.json` y cambiar `Server=LAPTOP-5EUO28BN\\SQLEXPRESS04` por el nombre de su servidor (las dos barras `\\` son necesarias).
3. **Encender la API.** En una terminal, dentro de la carpeta del proyecto:
   ```
   dotnet run --project Panaderia.Api
   ```
   Debe decir que escucha en `http://0.0.0.0:5080`. Dejar esa ventana abierta.
4. **Abrir el cliente.** En otra terminal:
   ```
   dotnet run --project Panaderia.Escritorio
   ```
   (o ejecutar `Panaderia.Escritorio` desde Visual Studio). En la primera pantalla dejar `http://localhost:5080` y pulsar **Conectar**.

Para ejecutar los dos desde Visual Studio: clic derecho a la solución → *Configurar proyectos de inicio* → *Varios proyectos* → `Panaderia.Api` y `Panaderia.Escritorio` en **Iniciar**.

### Probarlo en dos computadoras (arquitectura distribuida)

1. En la computadora del servidor: ejecutar la API y permitirla en el firewall de Windows (puerto TCP 5080). Averiguar su IP con `ipconfig`.
2. En la otra computadora: ejecutar solo `Panaderia.Escritorio` y, en la pantalla de conexión, escribir `http://IP-DEL-SERVIDOR:5080`.

## 5. Dónde está cada requisito del profesor

| Requisito | Dónde se ve |
|---|---|
| Conexión a base de datos | `Panaderia.Datos/ConexionBD.cs` y `BaseDeDatos/script.sql` (SQL Server) |
| Separación de capas | Los 6 proyectos de la sección 2 |
| Arquitectura distribuida | API REST (`Panaderia.Api`) + cliente Windows Forms (`Panaderia.Escritorio`) comunicados por HTTP/JSON |
| Idea del proyecto | Sección 1 y documento de requerimientos |
| Diseño preliminar | Diagrama de clases (sección 6) y documento de requerimientos |
| Implementación inicial | Primeras tareas del curso: consola con listas (Tarea 2), POO (Tarea 3) y base de datos (Tarea 4) |
| Clases normales | `Categoria`, `Cliente`, `Venta`, `DetalleVenta`, `Precio` |
| Constructores | Varios constructores por clase, con encadenamiento (`: this(...)`, `: base(...)`) |
| Clases abstractas | `Entidad` (método abstracto `Validar`) y `Producto` (`Tipo`, `UnidadMedida`, `TasaImpuesto`, `PorcentajeDescuento`, `Describir`), implementados por `Pan`, `Bizcocho` y `Bebida`; también `ControladorBase` |
| Sobrecargas | `Precio.CalcularTotal` (3 versiones), `ProductoServicio.Buscar` (por nombre, categoría o rango), `ProductoFabrica.Crear`, `Convertidor.ADto`, `Venta.AgregarDetalle`, `Listar` con y sin filtro, `Confirmar` y los constructores de cada formulario |
| Optimización | Ver sección 7 |
| Presentación | Archivo de la presentación entregado aparte |

## 6. Diagrama de clases

```mermaid
classDiagram
    class Entidad {
        <<abstract>>
        +int Id
        +Validar()* void
        +AsignarId(int id) void
    }
    class Producto {
        <<abstract>>
        +string Nombre
        +Categoria Categoria
        +Precio Precio
        +int Stock
        +decimal Medida
        +PorcentajeDescuento(int cantidad)* decimal
        +Describir()* string
        +CalcularTotal(int cantidad) decimal
        +PrecioConImpuesto() decimal
    }
    class Pan
    class Bizcocho
    class Bebida
    class Categoria {
        +string Nombre
    }
    class Cliente {
        +string Nombre
        +string Telefono
        +string Email
    }
    class Precio {
        +decimal Monto
        +string Moneda
        +CalcularTotal(int cantidad) decimal
        +CalcularTotal(int cantidad, decimal descuento) decimal
        +CalcularTotal(int cantidad, decimal descuento, decimal impuesto) decimal
    }
    class Venta {
        +DateTime Fecha
        +decimal Total
        +AgregarDetalle(Producto producto, int cantidad) void
        +AgregarDetalle(DetalleVenta detalle) void
    }
    class DetalleVenta {
        +int Cantidad
        +decimal PrecioUnitario
        +decimal Subtotal
    }
    class ProductoFabrica {
        +Crear(string tipo, ...) Producto
    }

    Entidad <|-- Producto
    Entidad <|-- Categoria
    Entidad <|-- Cliente
    Entidad <|-- Venta
    Producto <|-- Pan
    Producto <|-- Bizcocho
    Producto <|-- Bebida
    Producto --> Categoria
    Producto --> Precio
    Venta "1" *-- "1..*" DetalleVenta
    Venta --> Cliente : opcional
    ProductoFabrica ..> Producto : crea
```

## 7. Optimización

- **Base de datos:** consultas con parámetros; una sola consulta con `JOIN` para traer producto y categoría; una consulta `IN` para traer todos los productos de una venta (en vez de una por producto); índices en las columnas más buscadas (`script.sql`).
- **Conexiones:** se abren lo más tarde posible y se cierran siempre (`finally`); SqlClient reutiliza conexiones con su pool.
- **Transacción en las ventas:** cabecera, líneas y descuento de stock se guardan juntos; el `UPDATE ... WHERE Stock >= @cantidad` evita stock negativo si dos ventas ocurren a la vez.
- **Memoria:** las listas se crean con su capacidad exacta; un solo objeto de cada servicio compartido (inyección de dependencias).
- **Cliente:** un solo `HttpClient` reutilizado; todas las llamadas son asíncronas, así la ventana no se congela mientras espera al servidor.

## 8. Notas

- Las tasas de impuesto y los descuentos por cantidad son **valores de ejemplo** definidos en `Pan`, `Bizcocho` y `Bebida`; se cambian en una sola línea por clase.
- Esta versión no tiene inicio de sesión ni HTTPS; sería lo primero a agregar para un uso real.
- Siguiendo las indicaciones del profesor, el código no usa `static` ni líneas `using`. Los espacios de nombres comunes los trae el proyecto con `ImplicitUsings`, y en `Panaderia.Api.csproj` hay una sola entrada `<Using>` para los atributos de los controladores.
