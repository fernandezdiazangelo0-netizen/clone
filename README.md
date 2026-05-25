# LuxuryCo

LuxuryCo es una aplicación web de comercio electrónico y gestión dividida en múltiples capas que ofrece una experiencia robusta tanto para el usuario final como para la gestión administrativa. Está desarrollada utilizando el ecosistema de .NET 9 y se apoya en PostgreSQL (Supabase) como base de datos principal.

## Estructura del Proyecto

El proyecto está compuesto por tres soluciones/proyectos principales:

1. **LuxuryCo.Front** (Frontend / Interfaz de Usuario)
2. **LuxuryCo.Back** (Backend / API REST)
3. **LuxuryCo.Database** (Capa de Acceso a Datos / Entidades)

A continuación, se detalla cada uno de los componentes y los sistemas que utilizan.

---

### 1. LuxuryCo.Front (Aplicación Web - MVC)
Es la interfaz web de la aplicación construida con **ASP.NET Core MVC** (.NET 9). Se encarga de la presentación de la información al usuario, la navegación y la interacción.

**Características y Sistemas Utilizados:**
- **Framework:** ASP.NET Core MVC (Controladores y Vistas).
- **Autenticación y Sesiones:** Utiliza un sistema tradicional de Cookies (`CookieAuthenticationDefaults`) y manejo de sesión distribuida en memoria (Session/Cache) para mantener el estado del usuario (por ejemplo, inicio de sesión o carrito de compras).
- **Acceso a Datos:** Se comunica directamente con la base de datos a través de Entity Framework Core utilizando el proyecto `LuxuryCo.Database`.

---

### 2. LuxuryCo.Back (API REST)
Es el backend del sistema, expuesto como una **API Web** construida en **ASP.NET Core** (.NET 9). Esta capa centraliza la lógica de negocio, seguridad y servicios de integración con terceros.

**Características y Sistemas Utilizados:**
- **Framework:** ASP.NET Core Web API.
- **Autenticación y Autorización:** Implementa seguridad mediante **JWT (JSON Web Tokens)** para validar y autorizar las peticiones entrantes.
- **Seguridad y Criptografía:** 
  - Utiliza **BCrypt.Net-Next** para el hashing seguro de contraseñas.
  - Integra **GoogleAuthenticator** para implementar autenticación de dos factores (2FA).
- **Envío de Correos (SMTP):** Configuración incorporada para el envío de notificaciones y correos electrónicos utilizando los servicios SMTP (como Gmail).
- **Integración con Supabase:** Hace uso del SDK `supabase-csharp` para interactuar con los servicios adicionales de Supabase, probablemente para manejo de almacenamiento (storage) o validaciones específicas.

---

### 3. LuxuryCo.Database (Capa de Datos)
Es una biblioteca de clases (Class Library) en .NET 9 que centraliza todo el modelo de datos de la aplicación. Tanto el *Front* como el *Back* hacen referencia a este proyecto para interactuar con la base de datos.

**Características y Sistemas Utilizados:**
- **ORM:** Entity Framework Core 9.
- **Base de Datos Relacional:** PostgreSQL, hospedada en **Supabase**.
- **Identity Framework:** Utiliza `Microsoft.AspNetCore.Identity.EntityFrameworkCore` para el manejo de identidades, roles y usuarios, adaptado para integrarse con PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`).

---

## Sistemas de Terceros y Tecnologías Clave

- **.NET 9:** Framework principal de desarrollo para todos los componentes.
- **PostgreSQL (vía Supabase):** El sistema gestor de base de datos relacional. Supabase proporciona la infraestructura en la nube para la base de datos `postgres`.
- **Entity Framework Core (Npgsql):** Herramienta ORM para traducir el código C# a consultas SQL en PostgreSQL.
- **JWT (JSON Web Tokens):** Para el aseguramiento y autorización de la API.
- **BCrypt:** Sistema de cifrado de contraseñas.
- **Autenticador de Google (2FA):** Para la verificación en dos pasos, brindando una capa adicional de seguridad a las cuentas.
- **Servidor SMTP (Gmail):** Configurado en el backend para el envío automatizado de correos electrónicos.

## Scripts y Mantenimiento de Base de Datos
En la raíz del proyecto y en carpetas de `scratch`, se incluyen varios archivos SQL (ej. `add_men_products.sql`, `seed_categorias.sql`, `build_schema.sql`, `supabase_seed.sql`) que sirven para:
- Crear o migrar los esquemas de la base de datos.
- Poblar la base de datos con información inicial (Seeding) como categorías, productos y usuarios administradores.
- Realizar limpieza y mantenimiento.

## Entorno y Ejecución
- Los archivos `appsettings.json` y `appsettings.Development.json` (presentes en Front y Back) contienen las cadenas de conexión (`ConnectionStrings`), claves JWT, credenciales SMTP y de Supabase.
- El proyecto se puede ejecutar abriendo la solución `LuxuryCo.sln` en Visual Studio y ejecutando ambos perfiles de inicio (tanto el Back para la API como el Front para la Web).
