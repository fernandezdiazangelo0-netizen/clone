# LuxuryCo

<<<<<<< HEAD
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
=======
LuxuryCo es una plataforma de comercio electrónico de alta gama que ofrece una experiencia de compra personalizada mediante la integración de un asistente de Inteligencia Artificial (AI Stylist). El sistema cuenta con un panel de administración completo, autenticación de usuarios, gestión de inventario y un widget conversacional de recomendaciones de estilo integrado en el portal del cliente.

## 🚀 Características Principales

- **E-Commerce Completo**: Catálogo de productos, gestión de marcas y procesamiento de carrito de compras.
- **Panel de Administración**: Gestión CRUD (Crear, Leer, Actualizar, Eliminar) para usuarios, productos y marcas con roles de acceso (Admin/Usuario).
- **AI Stylist (Asistente Inteligente)**: Widget de chat integrado en el frontend que mantiene un historial persistente de conversaciones en base de datos, proporcionando recomendaciones personalizadas de productos.
- **Autenticación y Seguridad**: Sistema de registro y login seguro, con manejo de roles y sesiones.
- **Diseño Moderno y Responsivo**: Interfaz construida con vistas MVC estructuradas, diseño visual atractivo para comercio de lujo.

## 🛠️ Tecnologías Utilizadas

- **Frontend**: ASP.NET Core MVC (`LuxuryCo.Front`), HTML5, CSS3, JavaScript. Vistas Razor (`.cshtml`).
- **Backend**: ASP.NET Core (`LuxuryCo.Back`), C#.
- **Base de Datos**: Entity Framework Core (`LuxuryCo.Database`), PostgreSQL / SQL Server. Modelado de base de datos relacional.
- **Integración de IA**: Servicios de IA para el chat del estilista con soporte de memoria conversacional en base de datos.

## 📁 Estructura del Proyecto

La solución está dividida en tres capas principales:

- `LuxuryCo.Front/`: Proyecto web MVC que maneja la interfaz de usuario, vistas, controladores del cliente y recursos estáticos (`wwwroot`).
- `LuxuryCo.Back/`: Lógica de negocio, servicios (ej. `IAiService`) y lógica de autenticación/API.
- `LuxuryCo.Database/`: Contexto de Entity Framework (`LuxuryCoDbContext`), modelos de dominio (ej. `HistorialChatAi`, `Productos`, `Usuarios`) y migraciones.

## ⚙️ Configuración y Ejecución

### Prerrequisitos
- [.NET SDK](https://dotnet.microsoft.com/download) (versión 7.0 u 8.0)
- Servidor de base de datos SQL Server o PostgreSQL configurado.
- IDE recomendado: Visual Studio 2022 o Visual Studio Code.

### Pasos para ejecutar localmente

1. **Clonar el repositorio**:
   ```bash
   git clone https://github.com/tu-usuario/LuxuryCo.git
   cd LuxuryCo
   ```

2. **Configurar la Base de Datos**:
   - Actualiza la cadena de conexión (`DefaultConnection`) en los archivos `appsettings.json` para apuntar a tu servidor de base de datos local.
   - Aplica las migraciones de Entity Framework para generar las tablas:
     ```bash
     dotnet ef database update --project LuxuryCo.Database --startup-project LuxuryCo.Front
     ```

3. **Ejecutar la aplicación**:
   - Desde la terminal en la raíz de la solución, puedes compilar y ejecutar el proyecto frontend:
     ```bash
     cd LuxuryCo.Front
     dotnet run
     ```
   - Abre tu navegador en la URL indicada por la consola (ej. `http://localhost:5000` o `https://localhost:7001`).

## 🤝 Contribución

Las contribuciones son bienvenidas. Si deseas mejorar el proyecto, por favor abre un issue para discutir los cambios o envía un Pull Request directamente.

---
*Desarrollado para ofrecer la mejor experiencia en compras de lujo impulsadas por Inteligencia Artificial.*
>>>>>>> upstream/master
