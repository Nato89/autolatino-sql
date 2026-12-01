import { useState, useEffect } from 'react';
import {
    downloadCreditFile,
    getCreditFileUrl,
} from '../services/cloudinaryService';
import type { CreditApplication, CreditApplicationFile } from '../types/credit';

export const useStudyDocuments = (application: CreditApplication) => {
    const [fullImage, setFullImage] = useState<string | null>(null);
    const [signedUrls, setSignedUrls] = useState<Record<string, string>>({});
    const [documentError, setDocumentError] = useState('');

    useEffect(() => {
        let active = true;

        const fetchUrls = async (): Promise<void> => {
            setDocumentError('');
            try {
                const urlEntries = await Promise.all(application.archivos.map(async (file) => [
                    file.publicId,
                    await getCreditFileUrl(file),
                ] as const));
                if (active) setSignedUrls(Object.fromEntries(urlEntries));
            } catch (error) {
                if (active) {
                    setDocumentError(error instanceof Error ? error.message : 'No se pudieron cargar los documentos.');
                }
            }
        };

        setSignedUrls({});
        if (application.archivos.length > 0) void fetchUrls();

        return () => {
            active = false;
        };
    }, [application.id, application.archivos]);

    const handleDownload = async (file: CreditApplicationFile): Promise<void> => {
        try {
            await downloadCreditFile(file);
        } catch (error) {
            setDocumentError(error instanceof Error ? error.message : 'No se pudo descargar el archivo.');
        }
    };

    const handleEnviarWhatsApp = () => {
        const message = `
            Solicitud de crédito:
            Nombre: ${application.nombres}
            Cédula: ${application.cedula}
            Celular: ${application.celular}
            Email: ${application.email}
            Ocupación: ${application.ocupacion}
            Ingresos: ${application.ingresos}
            Ref. Personal: ${application.refPersonalNombre} - ${application.refPersonalTel}
            Ref. Familiar: ${application.refFamiliarNombre} - ${application.refFamiliarTel}
        `.trim();

        window.open(`https://wa.me/573162489745?text=${encodeURIComponent(message)}`, '_blank');
    };

    return {
        fullImage,
        setFullImage,
        signedUrls,
        documentError,
        handleDownload,
        handleEnviarWhatsApp,
    };
};
