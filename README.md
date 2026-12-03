# Portfolio de Javier Saugar (javisaugar.com)

Web personal hecha con **C# · ASP.NET Core MVC · Razor**, con el diseño "JaviSaugar — Developer Portfolio" (bento-grid, modo oscuro por defecto, acentos índigo y ámbar). Lista para desplegar con **Docker**.

## Qué incluye

- Home de una página: Hero, premio del hackathon, Sobre mí, Proyectos (con filtros), Stack, Trayectoria y Contacto.
- Página de caso de estudio por proyecto (`/projects/{slug}`).
- Tema claro/oscuro y selector ES / EN (se recuerdan en el navegador).
- Formulario de contacto real con token anti-CSRF, campo señuelo anti-spam y envío por SMTP.
- SEO básico: `sitemap.xml`, `robots.txt`, metadatos y JSON-LD. Endpoint `/health`.
- Estilos con Tailwind (CDN) y la configuración del diseño en `wwwroot/js/tailwind-config.js`.

## Ejecutarlo en local

Requisitos: [.NET SDK 10](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

> Con otra versión del SDK, cambia `net10.0` en `Portfolio.csproj` y las imágenes `10.0` del `Dockerfile`.

## Añadir o editar proyectos

Todo está en `Data/projects.json`. Cada proyecto:

| Campo | Para qué sirve |
|---|---|
| `slug` | URL del caso de estudio (`/projects/mi-proyecto`). |
| `title`, `summary` | Texto de la tarjeta. |
| `categories` | Filtros: `power-platform`, `web`, `desktop`, `other`. |
| `technologies`, `badge` | Etiquetas de la tarjeta. |
| `imageUrl`, `repoUrl` | Imagen (mejor en `wwwroot/images/`) y enlace al código. |
| `featured` | `true` para que salga como destacado bajo el hero. |
| `case` | Opcional. Si existe, la tarjeta enlaza a una página de caso de estudio. |

> **Revisa el contenido.** Algunos textos vienen del diseño y son de ejemplo: los proyectos Portal Académico DAM, SyncFlow .NET y AprobarYa, y los detalles técnicos del caso Alcorcón Conecta (duración, arquitectura, código). Sustitúyelos por los reales.

## Imágenes

Las imágenes de Alcorcón Conecta, SyncFlow, AprobarYa y tu retrato apuntan a las URLs del diseño (`googleusercontent.com`), que pueden caducar. Descárgalas, guárdalas en `wwwroot/images/` y cambia las rutas en `Data/projects.json` y en `Views/Home/Index.cshtml` (retrato).

## CV

Si guardas tu CV como `wwwroot/cv/CV_Javier_Saugar.pdf`, aparece solo el botón "Descargar CV" en el hero.

## Formulario de contacto (correo)

Sin configurar, los mensajes solo quedan en el log. Para recibirlos por email define variables de entorno:

```
Contact__ToEmail   tu correo de destino
Smtp__Host         servidor SMTP
Smtp__Port         587
Smtp__User         usuario SMTP
Smtp__Password     contraseña o clave de aplicación SMTP
Smtp__From         remitente
```

No subas contraseñas al repositorio.

## Despliegue

**Vercel no ejecuta ASP.NET Core**, por eso hay un `Dockerfile` para alojarlo en Render, Railway, Fly.io o Azure. Vercel sirve para gestionar el dominio y su DNS.

1. Sube el repositorio a GitHub.
2. En Render: **New → Web Service**, conecta el repo y elige **Docker** (o usa `render.yaml`).
3. Añade las variables SMTP y comprueba `/health`.
4. Añade `javisaugar.com` y `www.javisaugar.com` como dominios personalizados en el hosting y crea en el DNS (por ejemplo el de Vercel) los registros que indique.

## Estructura

```
Controllers/   HomeController, ProjectsController
Models/        Project, CaseStudy, ContactForm
Services/      ProjectService (lee el JSON), ContactService (SMTP)
Views/         Home/Index, Projects/Details, Shared (layout, error)
Data/          projects.json
wwwroot/       js (tema, filtros, idioma), css, images, cv
Dockerfile     imagen de producción
```
