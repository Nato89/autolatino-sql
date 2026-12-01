export interface CreditApplication {
    id: string;
    nombres: string;
    cedula: string;
    celular: string;
    email: string;
    ocupacion: string;
    ingresos: string;
    refPersonalNombre: string;
    refPersonalTel: string;
    refFamiliarNombre: string;
    refFamiliarTel: string;
    archivos: CreditApplicationFile[];
    estado: 'Inicial' | 'En estudio' | 'Aprobado' | 'Negado';
    razonNegacion?: string;
    createdAt: string;
    updatedAt: string;
}

export interface CreditApplicationFile {
    publicId: string;
    resourceType: 'image' | 'raw';
}

export interface CreditApplicationStatus {
    nombres: string;
    estado: CreditApplication['estado'];
    razonNegacion: string | null;
}

export type CreditApplicationCreatePayload = Omit<
    CreditApplication,
    'id' | 'estado' | 'razonNegacion' | 'createdAt' | 'updatedAt'
>;