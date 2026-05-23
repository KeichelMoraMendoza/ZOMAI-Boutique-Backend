# ZOMAI Boutique - Backend 

Este repositorio contiene la lógica del lado del servidor y la API RESTful para el sistema de gestión integral **ZOMAI Boutique**.

El proyecto fue desarrollado utilizando una arquitectura limpia y modular, garantizando un flujo de datos seguro, eficiente y escalable para centralizar las operaciones del negocio.

## Tecnologías Utilizadas

* **Framework Principal:** .NET Core / Web API (C#).
* **Base de Datos:** SQL Server (Diseño relacional sólido).
* **Persistencia de Datos:** Entity Framework Core (Mapeo objeto-relacional / ORM).
* **Seguridad:** Autenticación y autorización basada en roles.

---

## Características Clave del Proyecto

* **Arquitectura Basada en Controladores (Controllers):** Endpoints estructurados y limpios para responder eficientemente a las peticiones HTTP del cliente.
* **Modelado de Datos Avanzado:** Modelos de datos bien estructurados que reflejan fielmente las entidades del negocio (Productos, Ventas, Clientes, Usuarios).
* **Patrón Repositorio (Repository Pattern):** Abstracción de la lógica de acceso a datos para un código más limpio, mantenible y desacoplado.
* **Gestión de Configuración:** Centralización segura de cadenas de conexión y entornos mediante archivos `appsettings.json`.

---

## Estructura del Código

* `/Controllers`: Endpoints de la API encargados de recibir las solicitudes del Frontend y retornar las respuestas correspondientes.
* `/Data`: Contexto de la base de datos (`DbContext`) y configuraciones de Entity Framework.
* `/Modelos`: Clases de C# que definen las tablas de la base de datos y la estructura de la información.
* `/Repositorio`: Lógica de negocio encargada de las consultas y transacciones directas con SQL Server.
