# AutoLatino SQL - Estado actual

## Resumen

AutoLatino SQL es una aplicación web para una concesionaria de vehículos. El frontend está desplegado en Firebase Hosting y el backend .NET en Render. Neon PostgreSQL almacena vehículos, contactos y solicitudes de crédito; Cloudinary almacena sus archivos. Firebase Authentication atiende el inicio de sesión.

- **Frontend:** https://autolatino-sql.web.app/
- **API:** https://autolatino-sql-api.onrender.com/
- **Health check de Neon:** https://autolatino-sql-api.onrender.com/api/health/database

La lógica reutilizable de React está organizada en hooks y contextos. La seguridad, las reglas de acceso y el tratamiento de datos personales deben seguir revisándose y manteniéndose.

## Arquitectura actual

- **Frontend:** React 19, TypeScript, Vite 8 y React Router DOM 7. Firebase Hosting publica el contenido compilado de `dist` en https://autolatino-sql.web.app/.
- **Datos de la aplicación:** Neon PostgreSQL almacena vehículos, imágenes de vehículos, solicitudes de crédito, archivos de crédito y contactos. Los servicios de React llaman la API .NET; el frontend ya no usa Firestore.
- **Inicio de sesión:** Firebase Authentication. El nombre del asesor también se conserva en `localStorage` para mostrarlo en la interfaz; ese dato local no es un mecanismo de autorización.
- **Estado compartido:** `src/context/AuthContext.tsx` expone el usuario autenticado y las acciones de sesión. `src/context/VehicleContext.tsx` comparte el inventario, el estado de carga y los filtros del catálogo mediante `useVehicles`; también expone `resetFilters` para restablecer los filtros a sus valores iniciales.
- **Archivos:** Cloudinary almacena imágenes públicas y archivos privados bajo `autolatino-sql/vehiculos` y `autolatino-sql/creditos`. Las rutas de borrado y lectura privada están limitadas a esa raíz.
- **Backend:** ASP.NET Core Minimal API sobre .NET 10, en `backend/Program.cs`, desplegada como servicio separado `autolatino-sql-api` en https://autolatino-sql-api.onrender.com/; no debe reutilizar la URL del servicio de la aplicación anterior. Gestiona Neon y Cloudinary, verifica ID tokens de Firebase para rutas administrativas y expone `GET /api/health/database`.
- **Estilos:** CSS Modules y hojas globales.

## Estructura actual del proyecto

```text
.
├─ .gitignore
├─ .dockerignore
├─ .oxlintrc.json
├─ .env.example
├─ .firebaserc
├─ Empaquetado.md
├─ README.md
├─ actual.md
├─ firebase.json
├─ index.html
├─ package.json
├─ package-lock.json
├─ tsconfig.json
├─ tsconfig.app.json
├─ tsconfig.node.json
├─ vite.config.ts
├─ backend/
│  ├─ Dockerfile
│  ├─ Program.cs
│  ├─ backend.csproj
│  ├─ appsettings.json
│  ├─ backend.http
│  └─ Properties/
│     └─ launchSettings.json
├─ docs/
│  ├─ catalogo.PNG
│  ├─ detalle-vehiculo.PNG
│  └─ panel-admin.PNG
├─ public/
│  └─ SVG/
│     ├─ favicon.svg
│     ├─ flecha-derecha.svg
│     └─ flecha-izquierda.svg
└─ src/
   ├─ App.tsx
   ├─ firebase.ts
   ├─ main.tsx
   ├─ assets/
   │  ├─ images/
   │  │  ├─ perfil_asesor.png
   │  │  ├─ Catalogo/
   │  │  │  ├─ Autolatino-logo.jpg
   │  │  │  ├─ renault-reverse.jpg
   │  │  │  ├─ renault-sandero1.jpg
   │  │  │  ├─ renault-sandero2 .jpg
   │  │  │  ├─ renault-sandero2.jpg
   │  │  │  ├─ renault-sandero3.jpg
   │  │  │  └─ renault-sandero4 - copia.jpg
   │  │  ├─ Hero/
   │  │  │  ├─ auto.png
   │  │  │  ├─ contacto.png
   │  │  │  ├─ financiacion.png
   │  │  │  ├─ seguro.png
   │  │  │  └─ vender.png
   │  │  ├─ Iconos/
   │  │  │  ├─ al-logo.svg
   │  │  │  ├─ arrow-next.svg
   │  │  │  ├─ arrow-prev.svg
   │  │  │  ├─ arrow-return.svg
   │  │  │  ├─ avatar.svg
   │  │  │  ├─ camera-icon.svg
   │  │  │  ├─ contraer.svg
   │  │  │  ├─ facebook.svg
   │  │  │  ├─ filter.svg
   │  │  │  ├─ instagram.svg
   │  │  │  ├─ menu.svg
   │  │  │  ├─ paperclip.svg
   │  │  │  ├─ upload.svg
   │  │  │  ├─ ver-todos.svg
   │  │  │  └─ wa.png
   │  │  └─ SVG/
   │  │     ├─ logo-icon.svg
   │  │     └─ logo-text.svg
   │  └─ styles/
   │     ├─ global.css
   │     └─ variables.css
   ├─ components/
   │  ├─ admin/
   │  │  ├─ AddVehicleModal/
   │  │  │  ├─ AddVehicleModal.module.css
   │  │  │  └─ AddVehicleModal.tsx
   │  │  ├─ EditVehicleModal/
   │  │  │  ├─ EditVehicleModal.module.css
   │  │  │  └─ EditVehicleModal.tsx
   │  │  ├─ LoginModal/
   │  │  │  ├─ LoginModal.module.css
   │  │  │  └─ LoginModal.tsx
   │  │  ├─ NegacionModal/
   │  │  │  ├─ NegacionModal.module.css
   │  │  │  └─ NegacionModal.tsx
   │  │  └─ StudyDetailModal/
   │  │     ├─ StudyDetailModal.module.css
   │  │     └─ StudyDetailModal.tsx
   │  ├─ common/
   │  │  ├─ Button/
   │  │  │  ├─ Button.module.css
   │  │  │  └─ Button.tsx
   │  │  ├─ ConfirmModal/
   │  │  │  ├─ ConfirmModal.module.css
   │  │  │  └─ ConfirmModal.tsx
   │  │  ├─ Footer/
   │  │  │  ├─ Footer.module.css
   │  │  │  └─ Footer.tsx
   │  │  ├─ InputField/
   │  │  │  ├─ InputField.module.css
   │  │  │  └─ InputField.tsx
   │  │  ├─ navbar/
   │  │  │  ├─ Navbar.module.css
   │  │  │  └─ navbar.tsx
   │  │  ├─ RangeFilter/
   │  │  │  ├─ RangeFilter.module.css
   │  │  │  └─ RangeFilter.tsx
   │  │  └─ whatsAppButton/
   │  │     ├─ whatsAppButton.module.css
   │  │     └─ whatsAppButton.tsx
   │  └─ public/
   │     ├─ Catalogo/
   │     │  ├─ Catalogo.module.css
   │     │  └─ Catalogo.tsx
   │     ├─ Contacto/
   │     │  ├─ Contacto.module.css
   │     │  └─ Contacto.tsx
   │     ├─ Credito/
   │     │  ├─ Credito.module.css
   │     │  └─ Credito.tsx
   │     ├─ Elegirnos/
   │     │  ├─ Elegirnos.module.css
   │     │  └─ Elegirnos.tsx
   │     ├─ FileUploader/
   │     │  ├─ FileUploader.module.css
   │     │  └─ FileUploader.tsx
   │     ├─ Hero/
   │     │  ├─ Hero.module.css
   │     │  ├─ Hero.tsx
   │     │  ├─ Slide.module.css
   │     │  └─ Slide.tsx
   │     └─ StatusModal/
   │        ├─ StatusModal.module.css
   │        └─ StatusModal.tsx
   ├─ context/
   │  ├─ AuthContext.tsx
   │  └─ VehicleContext.tsx
   ├─ data/
   │  ├─ auth.ts
   │  ├─ clients.ts
   │  ├─ creditApplications.ts
   │  └─ vehicles.ts
   ├─ hooks/
   │  ├─ useAdminContacts.ts
   │  ├─ useAdminCreditApplications.ts
   │  ├─ useAdminLogin.ts
   │  ├─ useAdminVehicles.ts
   │  ├─ useContactForm.ts
   │  ├─ useCreditForm.ts
   │  ├─ useCreditStatus.ts
   │  ├─ useStudyDocuments.ts
   │  ├─ useVehicleCatalog.ts
   │  ├─ useVehicleDetail.ts
   │  ├─ useVehicleForm.ts
   │  └─ useVehicleEditor.ts
   ├─ pages/
   │  ├─ admin/
   │  │  ├─ AdminDashboard/
   │  │  │  ├─ AdminDashboard.module.css
   │  │  │  └─ AdminDashboard.tsx
   │  │  ├─ AdminStudiesPage/
   │  │  │  ├─ AdminStudiesPage.module.css
   │  │  │  └─ AdminStudiesPage.tsx
   │  │  ├─ ClientesContacto/
   │  │  │  ├─ ClientesContacto.module.css
   │  │  │  └─ ClientesContacto.tsx
   │  │  └─ AdminVehiclesPage/
   │  │     ├─ AdminVehiclesPage.module.css
   │  │     └─ AdminVehiclesPage.tsx
   │  └─ public/
   │     ├─ HomePage.tsx
   │     ├─ VehicleDetailPage.module.css
   │     └─ VehicleDetailPage.tsx
   ├─ services/
   │  ├─ clientService.ts
   │  ├─ cloudinaryService.ts
   │  ├─ creditService.ts
   │  └─ vehicleService.ts
   └─ types/
      ├─ contact.ts
      ├─ credit.ts
      └─ vehicle.ts
```

El árbol enumera archivos no vacíos que forman parte de la aplicación, su configuración, documentación y recursos estáticos. Se omiten las carpetas vacías, la configuración local excluida por Git, dependencias instaladas (`node_modules`), artefactos generados (`.firebase/`, `dist`, `backend/bin/` y `backend/obj/`) y la carpeta de material archivado `borrar/`. `dist` se regenera con `npm run build`; no se versiona ni se edita manualmente. `src/components/common/RangeFilter/` implementa el control reutilizable para rangos del catálogo, y `src/components/public/FileUploader/` ofrece selección/arrastre de archivos y se reutiliza en el formulario de crédito y el modal para agregar vehículos. `Empaquetado.md` es una propuesta inicial elaborada antes de comenzar el proyecto; se menciona como referencia histórica, no como descripción de la estructura implementada.

### Endpoints del backend

| Método | Ruta | Uso |
|---|---|---|
| `GET` | `/api/vehicles` y `/api/vehicles/{id}` | Lee el catálogo y sus fotos ordenadas. |
| `POST`, `PUT`, `DELETE` | `/api/vehicles` | Crea, actualiza y elimina vehículos (Firebase requerido). |
| `POST` | `/api/contacts` | Recibe un mensaje público. |
| `GET`, `DELETE` | `/api/contacts` | Consulta y elimina contactos (Firebase requerido). |
| `POST` | `/api/credit-applications` | Recibe una solicitud pública con 1 o 2 referencias de archivo. |
| `GET` | `/api/credit-applications/status?cedula=...` | Consulta pública y mínima del estado por cédula. |
| `GET`, `PUT`, `DELETE` | `/api/credit-applications` | Consulta y gestiona solicitudes (Firebase requerido). |
| `POST` | `/api/upload/cedula` | Sube JPG/PNG/PDF privado a `autolatino-sql/creditos`. |
| `POST` | `/api/upload/vehiculo` | Sube JPG/PNG a `autolatino-sql/vehiculos` (Firebase requerido). |
| `GET` | `/api/cedula-url?publicId=...&resourceType=...` | Genera URL firmada (Firebase requerido). |
| `GET` | `/api/download?publicId=...&resourceType=...` | Descarga un archivo privado (Firebase requerido). |
| `POST` | `/api/delete` | Elimina un asset solo dentro de `autolatino-sql/` (Firebase requerido). |

El backend configura CORS para `http://localhost:5173`, `http://localhost:3000` y `https://autolatino-sql.web.app` / `https://autolatino-sql.firebaseapp.com`. Las rutas administrativas y los documentos privados validan el token de Firebase; CORS por sí solo no autoriza solicitudes.

## Funcionalidades implementadas

- **Sitio público:** página principal, navegación, catálogo y detalle de vehículos.
- **Catálogo:** consulta vehículos desde `VehicleContext` y permite filtrar por transmisión, precio, modelo/año y kilometraje. El botón **«Filtros»** del panel restablece todos los filtros con un clic.
- **Administración de vehículos:** consulta, alta, edición y eliminación en Neon. Las imágenes se suben a Cloudinary mediante el backend y se guardan en la tabla hija `vehicle_images`.
- **Solicitudes de crédito:** el formulario guarda los datos y las referencias a 1 o 2 archivos en Neon; los archivos JPG/PNG/PDF se guardan de forma privada en Cloudinary.
- **Procesos de crédito:** el panel consulta solicitudes desde Neon, permite cambiar estado y eliminar. Al cambiar una solicitud de «Negado» a otro estado, la API limpia la razón anterior. El acceso a los archivos privados requiere Firebase.
- **Consulta del estado:** permite buscar una solicitud por cédula y mostrar su estado.
- **Contactos:** el formulario guarda mensajes en Neon; el panel permite consultarlos, abrir WhatsApp y eliminarlos.
- **Acceso administrativo:** inicio de sesión con Firebase Authentication y navegación al panel.

Los archivos de ejemplo en `src/data/` no son la fuente de los flujos activos. Los ejemplos de vehículos, contactos y solicitudes permanecen comentados; el inicio de sesión tampoco utiliza el usuario mock conservado en `src/data/auth.ts`.

## Hooks de React

La carpeta `src/hooks/` contiene doce hooks propios que completan la extracción de lógica reutilizable:

- `useAdminContacts` mantiene la suscripción a contactos del panel y gestiona la selección y eliminación de un contacto.
- `useAdminCreditApplications` gestiona la suscripción a solicitudes de crédito en el panel, las agrupa por estado y expone las acciones para cambiar estados y eliminar solicitudes.
- `useAdminLogin` administra las credenciales, el inicio de sesión con Firebase Authentication y la navegación al panel.
- `useAdminVehicles` obtiene los vehículos y el estado de carga de `VehicleContext` mediante `useVehicles`; usa el servicio de vehículos para eliminarlos y mantiene los estados de edición y modales del panel.
- `useContactForm` administra los datos, el envío y el estado de confirmación del formulario público de contacto.
- `useCreditForm` encapsula el estado y el envío del formulario de crédito, incluida la subida de archivos y el guardado de la solicitud.
- `useCreditStatus` consulta solo el estado asociado a la cédula, sin descargar solicitudes completas al navegador público.
- `useStudyDocuments` obtiene URLs firmadas y descarga documentos privados con el token de Firebase.
- `useVehicleCatalog` obtiene vehículos, carga y filtros de `VehicleContext` mediante `useVehicles`; además expone `resetFilters` y las acciones de interfaz del catálogo.
- `useVehicleDetail` obtiene la lista de vehículos y el estado de carga de `VehicleContext` mediante `useVehicles`; utiliza el servicio de vehículos para la acción de eliminación y gestiona el detalle y su navegación.
- `useVehicleForm` controla el formulario de alta de vehículos y la subida de sus imágenes.
- `useVehicleEditor` administra el formulario de edición, las imágenes nuevas y existentes, y el guardado y eliminación de imágenes.

Estos hooks son utilizados por `ClientesContacto` (`useAdminContacts`), `AdminStudiesPage` (`useAdminCreditApplications`), `LoginModal` (`useAdminLogin`), `AdminVehiclesPage` (`useAdminVehicles`), `Contacto` (`useContactForm`), `Credito` (`useCreditForm`), `StatusModal` (`useCreditStatus`), `StudyDetailModal` (`useStudyDocuments`), `Catalogo` (`useVehicleCatalog`), `VehicleDetailPage` (`useVehicleDetail`), `AddVehicleModal` (`useVehicleForm`) y `EditVehicleModal` (`useVehicleEditor`). El estado local de presentación permanece en los componentes cuando corresponde; la lógica reutilizable de estos flujos está centralizada en sus hooks.

Los hooks `useVehicleCatalog`, `useVehicleDetail` y `useAdminVehicles` consumen el inventario desde `VehicleContext`. Los servicios usan la API; las listas se refrescan después de cambios locales, al recuperar foco y periódicamente.

## Configuración y ejecución local

Se requieren Node.js, npm y .NET 10. El frontend y el backend se ejecutan en terminales separadas.

1. Configura las variables del frontend en un archivo `.env` en la raíz:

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
   ```

   El frontend usa Firebase solo para autenticación y para desplegarse en Firebase Hosting. No configures Firestore. El backend valida los ID tokens del mismo proyecto mediante las claves públicas de Firebase, sin necesitar una clave de cuenta de servicio. Copia el UID del usuario administrador desde Firebase Console → Authentication → Users y agrégalo a `FIREBASE_ADMIN_UIDS`; en Render configura `FIREBASE_PROJECT_ID` y esa lista de UID separados por comas.

   En producción, `VITE_API_URL` debe apuntar a la URL verificada del nuevo servicio `autolatino-sql-api`. El valor se incorpora al bundle durante la compilación. El backend debe permitir en CORS el dominio final de Firebase Hosting; no uses la URL del backend de la aplicación anterior.

2. Configura el backend mediante variables de entorno de .NET:
   - `CloudinarySettings__CloudName`
   - `CloudinarySettings__ApiKey`
   - `CloudinarySettings__ApiSecret`
   - `DATABASE_URL` (cadena de conexión de Neon)

   En desarrollo, el backend carga `DATABASE_URL` desde el `.env` de la raíz; en Render, configura esa variable en el entorno del servicio. Mantén las credenciales fuera del control de versiones. El `.gitignore` excluye `.env` y `.env.*` (excepto `.env.example`), `backend/appsettings.Development.json` y las carpetas de compilación `backend/bin/` y `backend/obj/`. No subas secretos al repositorio.

   En TablePlus, ejecuta `database/tablas_iniciales.sql` una sola vez si las tablas aún no existen. `GET /api/health/database` ejecuta `SELECT 1` contra Neon. En Render configura `DATABASE_URL`, `FIREBASE_PROJECT_ID`, `FIREBASE_ADMIN_UIDS` y las tres variables `CloudinarySettings__*`.

3. En una terminal, instala dependencias e inicia Vite:

   ```bash
   npm install
   npm run dev
   ```

4. En otra terminal, inicia la API:

   ```bash
   dotnet run --project backend/backend.csproj
   ```

   El perfil local de desarrollo publica HTTP en `http://localhost:5022`, que debe coincidir con `VITE_API_URL`.

   En VS Code también puedes iniciar la API con **F5** si el proyecto `backend` está seleccionado para depuración. **Shift+F5** detiene la API; mientras esté detenida, el frontend no podrá subir ni descargar archivos y puede mostrar `ERR_CONNECTION_REFUSED`. Presiona **F5** para iniciarla de nuevo.

### Diagnóstico básico con el depurador de C# Dev Kit

1. Abre `backend/Program.cs` y haz clic en el margen junto a una línea para poner un breakpoint (punto rojo).
2. Presiona **F5** para iniciar la API bajo el depurador y realiza en la app la acción que quieres investigar.
3. Cuando la ejecución se detenga, la línea amarilla indica dónde está pausado el programa. **F10** ejecuta esa línea y avanza sin entrar en funciones; **F5** continúa hasta el siguiente breakpoint.
4. En **Variables** o **Watch**, inspecciona valores solo después de que el programa haya ejecutado la línea que los asigna. Por ejemplo, en `/api/delete`, `path` se calcula antes de llamar a Cloudinary y `imgResult` solo existe después de ejecutar `await cloudinary.DestroyAsync(imgParams)`.
5. Las rutas de carga y borrado de esta aplicación solo usan la carpeta `autolatino-sql/`; no apuntes la API ni las pruebas a otra carpeta de Cloudinary.
6. Al terminar, usa **Shift+F5** para detener la depuración. Recuerda que esto apaga la API local.

Comandos del frontend:

```bash
npm run build    # Verifica TypeScript y compila para producción
npm run lint     # Ejecuta Oxlint
npm run preview  # Previsualiza la compilación
```

## Consideraciones de seguridad y operación

- Mantener protegidas `DATABASE_URL` y las credenciales de Cloudinary en el backend. No incluirlas en variables `VITE_*`.
- Mantener habilitada la autenticación Firebase; la API verifica sus ID tokens para acciones administrativas y documentos privados.
- Mantener los orígenes CORS alineados con los dominios locales y de producción autorizados.
- Mantener las operaciones de Cloudinary de esta aplicación dentro de `autolatino-sql/`.
- Probar responsive, accesibilidad y experiencia de usuario en los entornos de despliegue.
- Definir integraciones con CRM o correo si entran en el alcance.

## Despliegue de autolatino-sql

El frontend está publicado en https://autolatino-sql.web.app/ y la API en https://autolatino-sql-api.onrender.com/. Se verificaron `GET /api/health/database` (Neon conectado) y `GET /api/vehicles` (8 registros). La API usa Docker y `backend/Dockerfile`, con contexto de compilación en la raíz y puerto `10000`.

Para nuevos despliegues, conserva en Render `DATABASE_URL`, `FIREBASE_PROJECT_ID`, `FIREBASE_ADMIN_UIDS` y las variables `CloudinarySettings__*`. En el entorno de compilación del frontend configura `VITE_API_URL=https://autolatino-sql-api.onrender.com` y las variables `VITE_FIREBASE_*`. Despliega Hosting con `npm ci`, `npm run build` y `firebase deploy --only hosting --project autolatino-sql`.

No hay un workflow de GitHub Actions configurado para desplegar Firebase Hosting. `dist` es salida generada y está excluida de Git; compílala antes de cada despliegue. Nunca guardes secretos en el repositorio ni en variables `VITE_*`.
