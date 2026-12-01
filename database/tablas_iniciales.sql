-- 1. Tabla de Vehículos (sin arreglo de imágenes)
CREATE TABLE vehicles (
    id text NOT NULL DEFAULT gen_random_uuid()::text PRIMARY KEY,
    brand text NOT NULL,
    model text NOT NULL,
    year int4 NOT NULL,
    price numeric(14,2) NOT NULL,
    km int4 NOT NULL,
    transmission text NOT NULL,
    features text NULL
);

-- 2. Tabla de Imágenes de Vehículos (1 a 5)
CREATE TABLE vehicle_images (
    id serial NOT NULL PRIMARY KEY,
    vehicle_id text NOT NULL,
    url text NOT NULL,
    posicion int4 NOT NULL,
    CONSTRAINT fk_vehicle FOREIGN KEY (vehicle_id) 
        REFERENCES vehicles(id) ON DELETE CASCADE,
    CONSTRAINT uq_vehicle_posicion UNIQUE (vehicle_id, posicion),
    CONSTRAINT chk_posicion CHECK (posicion BETWEEN 1 AND 5)
);

-- 3. Tabla de Solicitudes de Crédito
CREATE TABLE credit_applications (
    id text NOT NULL DEFAULT gen_random_uuid()::text PRIMARY KEY,
    nombres text NOT NULL,
    cedula text NOT NULL,
    celular text NOT NULL,
    email text NOT NULL,
    ocupacion text NOT NULL,
    ingresos text NOT NULL,
    "refPersonalNombre" text NOT NULL,
    "refPersonalTel" text NOT NULL,
    "refFamiliarNombre" text NOT NULL,
    "refFamiliarTel" text NOT NULL,
    estado text NOT NULL DEFAULT 'Inicial',
    "razonNegacion" text NULL,
    "createdAt" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updatedAt" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 4. Tabla Hija de Archivos (Cloudinary) para los créditos
CREATE TABLE credit_application_files (
    id serial NOT NULL PRIMARY KEY,
    credit_application_id text NOT NULL,
    archivos text NOT NULL,
    "resourceType" text NOT NULL,
    position int4 NOT NULL,
    CONSTRAINT fk_credit_app FOREIGN KEY (credit_application_id) 
        REFERENCES credit_applications(id) ON DELETE CASCADE,
    CONSTRAINT uq_credit_position UNIQUE (credit_application_id, position),
    CONSTRAINT chk_resource_type CHECK ("resourceType" IN ('image', 'raw')),
    CONSTRAINT chk_position_max CHECK (position BETWEEN 1 AND 2)
);

-- 5. Tabla de Contactos (recreada en minúsculas, ya que la borraste)
CREATE TABLE contacts (
    id text NOT NULL DEFAULT gen_random_uuid()::text PRIMARY KEY,
    nombre text NOT NULL,
    celular text NOT NULL,
    email text NOT NULL,
    asunto text NOT NULL,
    mensaje text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP
);