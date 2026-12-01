# AutoLatino

![React 19](https://img.shields.io/badge/React-19-20232A?logo=react)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript)
![Vite](https://img.shields.io/badge/Vite-8-646CFF?logo=vite)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Firebase](https://img.shields.io/badge/Firebase-Auth%20%2B%20Hosting-FFCA28?logo=firebase)
![Cloudinary](https://img.shields.io/badge/Cloudinary-Media%20Storage-3448C5?logo=cloudinary)

Aplicación web para una concesionaria de vehículos. AutoLatino permite explorar el inventario, enviar solicitudes de contacto y crédito, y administrar vehículos, solicitudes y contactos desde un panel interno.

> **Estado:** preparando el despliegue público de `autolatino-sql`.

## Demo y cuentas de prueba

- **Demo en vivo:** pendiente de desplegar y verificar en Firebase Hosting.
- **Cuenta de prueba:** se documentará cuando exista un entorno demo aislado; no se publican aquí credenciales administrativas del entorno actual.

## Funcionalidades

- Catálogo público de vehículos con filtros y páginas de detalle.
- Formulario de contacto con seguimiento de mensajes desde el panel.
- Solicitudes de crédito con archivos adjuntos y consulta del estado del proceso.
- Panel administrativo para gestionar vehículos, solicitudes de crédito y contactos.
- Inicio de sesión mediante Firebase Authentication.

## Capturas de pantalla

Reemplaza estas rutas con las capturas del proyecto cuando estén disponibles:

![Catálogo de vehículos](./docs/catalogo.PNG)

![Detalle de vehículo](./docs/detalle-vehiculo.PNG)

![Panel administrativo](./docs/panel-admin.PNG)

## Arquitectura y tecnologías

- **Frontend:** React 19, TypeScript, Vite 8 y React Router DOM 7.
- **Datos:** Neon PostgreSQL almacena vehículos, imágenes relacionadas, solicitudes de crédito, archivos relacionados y contactos. React consume los endpoints de la API .NET.
- **Autenticación:** Firebase Authentication.
- **Archivos:** Cloudinary almacena imágenes de vehículos y documentos privados de crédito bajo `autolatino-sql/`.
- **Backend:** ASP.NET Core Minimal API sobre .NET 10. Se desplegará como servicio independiente `autolatino-sql-api` en Render. Gestiona Neon y Cloudinary, valida tokens de Firebase para rutas administrativas y ofrece `GET /api/health/database` para comprobar Neon.
- **Estilos y calidad:** CSS Modules y Oxlint.

## Estructura del proyecto

- `src/`: aplicación frontend en React y TypeScript (componentes, páginas, contextos, hooks, servicios y tipos).
- `backend/`: API ASP.NET Core Minimal API para Neon, Cloudinary y validación de Firebase Authentication.

La estructura completa del proyecto está documentada en [`actual.md`](./actual.md).

## Requisitos

- Node.js y npm.
- .NET 10 SDK.
- Un proyecto de Firebase con Authentication y Hosting configurados.
- Un proyecto PostgreSQL en Neon.
- Una cuenta de Cloudinary.

## Configuración local

El frontend y el backend se ejecutan en terminales separadas.

### 1. Configurar Firebase y el frontend

Crea un archivo `.env` en la raíz y configura los valores de la aplicación web de Firebase y la URL local del backend:

```dotenv
VITE_FIREBASE_API_KEY=
VITE_FIREBASE_AUTH_DOMAIN=
VITE_FIREBASE_PROJECT_ID=autolatino-sql
VITE_FIREBASE_STORAGE_BUCKET=
VITE_FIREBASE_MESSAGING_SENDER_ID=
VITE_FIREBASE_APP_ID=
VITE_API_URL=http://localhost:5022
FIREBASE_PROJECT_ID=autolatino-sql
FIREBASE_ADMIN_UIDS=replace-with-your-firebase-user-uid
DATABASE_URL=postgresql://usuario:contraseña@host/neondb?sslmode=require
CloudinarySettings__CloudName=
CloudinarySettings__ApiKey=
CloudinarySettings__ApiSecret=
```

Habilita Firebase Authentication. El frontend y el backend usan el proyecto `autolatino-sql`. El backend valida los ID tokens con las claves públicas de Firebase; no necesita una clave JSON de cuenta de servicio. En Firebase Console, copia el UID de tu cuenta desde **Authentication → Users** y colócalo en `FIREBASE_ADMIN_UIDS`. Solo esos UID podrán usar las rutas administrativas; sin UID configurados el acceso se deniega. En Render configura ambos valores en el servicio backend. Las variables `VITE_*` se incluyen en el código del navegador; no pongas secretos en ellas.

### 2. Configurar Cloudinary para el backend

Configura las variables `CloudinarySettings__CloudName`, `CloudinarySettings__ApiKey` y `CloudinarySettings__ApiSecret` en el entorno donde ejecutarás la API. No pongas esos secretos en variables `VITE_*`, ni guardes credenciales reales en `appsettings.json` o en el repositorio.

### 3. Conectar Neon PostgreSQL

Ejecuta una sola vez [`database/tablas_iniciales.sql`](./database/tablas_iniciales.sql) en TablePlus si las cinco tablas aún no existen. Define `DATABASE_URL` en el `.env` de la raíz con la cadena de conexión de Neon. El backend lee ese archivo local sin exponer la variable al bundle del frontend. En Render configura `DATABASE_URL` como variable de entorno del servicio backend. No uses el prefijo `VITE_` para esta credencial.

La conexión se verifica en `GET /api/health/database`.

### 4. Iniciar la aplicación

Terminal del frontend:

```bash
npm install
npm run dev
```

Terminal del backend, con las variables de Cloudinary y Firebase configuradas:

```bash
dotnet run --project backend/backend.csproj --launch-profile http
```

El backend local escucha en `http://localhost:5022`, que debe coincidir con `VITE_API_URL`. CORS está configurado para los orígenes locales `http://localhost:5173` y `http://localhost:3000`. Si cambias variables del frontend, reinicia Vite para que las vuelva a cargar.

## Scripts del frontend

```bash
npm run dev      # Inicia el servidor de desarrollo
npm run build    # Verifica TypeScript y genera la compilación
npm run lint     # Ejecuta Oxlint
npm run preview  # Previsualiza la compilación
```

## Despliegue

El despliegue público está pendiente; las direcciones se añadirán aquí después de verificar los servicios nuevos. No reutilices la URL del backend de la aplicación anterior.

### API en Render

1. Crea un servicio **Web Service** llamado `autolatino-sql-api`, conectado a este repositorio.
2. Selecciona **Docker**. Deja el contexto en la raíz del repositorio y usa `backend/Dockerfile`.
3. Configura el puerto `10000` y el health check `/api/health/database`.
4. Define en Render los secretos `DATABASE_URL`, `FIREBASE_PROJECT_ID`, `FIREBASE_ADMIN_UIDS` y `CloudinarySettings__CloudName`, `CloudinarySettings__ApiKey`, `CloudinarySettings__ApiSecret`.
5. Comprueba el health check y `GET /api/vehicles` antes de publicar el frontend.

### Frontend en Firebase Hosting

1. Configura las variables `VITE_FIREBASE_*` y `VITE_API_URL` para producción en el entorno de compilación. `VITE_API_URL` debe ser la URL verificada de `autolatino-sql-api`.
2. Compila y despliega desde la raíz:

   ```bash
   npm ci
   npm run build
   firebase deploy --only hosting --project autolatino-sql
   ```

Firebase Hosting sirve `dist`, que se regenera en cada compilación y está excluida de Git. Las variables `VITE_*` se incorporan al bundle; nunca incluyas secretos en ellas. La configuración actual no contiene un workflow de GitHub Actions para desplegar Hosting.

## API

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/vehicles` | Lista pública con fotos ordenadas. |
| `POST`, `PUT`, `DELETE` | `/api/vehicles` | CRUD administrativo autenticado. |
| `POST` | `/api/contacts` | Recibe mensajes públicos de contacto. |
| `GET`, `DELETE` | `/api/contacts` | Consulta y eliminación administrativa autenticada. |
| `POST` | `/api/credit-applications` | Recibe solicitudes públicas con 1 o 2 archivos. |
| `GET`, `PUT`, `DELETE` | `/api/credit-applications` | Consulta y gestión administrativa autenticada. |
| `GET` | `/api/credit-applications/status?cedula=...` | Consulta pública de estado, sin datos completos. |
| `POST` | `/api/upload/cedula` | Sube JPG/PNG/PDF privado a `autolatino-sql/creditos`. |
| `POST` | `/api/upload/vehiculo` | Sube JPG/PNG a `autolatino-sql/vehiculos` (Firebase requerido). |
| `GET` | `/api/cedula-url?publicId=...&resourceType=...` | URL firmada (Firebase requerido). |
| `GET` | `/api/download?publicId=...&resourceType=...` | Descarga privada (Firebase requerido). |
| `POST` | `/api/delete` | Elimina solo assets `autolatino-sql/` (Firebase requerido). |

## Consideraciones de seguridad y operación

- Mantener `DATABASE_URL`, `FIREBASE_PROJECT_ID` y las credenciales de Cloudinary en el backend, nunca en variables `VITE_*`.
- Mantener Firebase Authentication habilitado: la API valida ID tokens para acciones administrativas y documentos privados.
- Configurar CORS con los dominios autorizados para producción.
- Las operaciones de Cloudinary de esta aplicación deben permanecer bajo `autolatino-sql/`; no usar la carpeta `autolatino`.
- Antes de hacer público el repositorio, rota las credenciales de prueba que hayan sido versionadas y limpia el historial de Git con un procedimiento revisado. Borrar una credencial del README actual no la elimina de los commits anteriores.

## Licencia

Proyecto privado. Todos los derechos reservados.
