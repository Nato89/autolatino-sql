import { useState, useEffect } from 'react';
import type { CreditApplication } from '../types/credit';
import { subscribeToCreditApplications, deleteCreditApplication, updateCreditApplication } from '../services/creditService';

export const useAdminCreditApplications = () => {
    // 1. Aquí van los estados
    const [applications, setApplications] = useState<CreditApplication[]>([]);
    const [deletingApplication, setDeletingApplication] = useState<string | number | null>(null);
    const [viewingApplication, setViewingApplication] = useState<string | number | null>(null);
    const [negatingApplication, setNegatingApplication] = useState<string | number | null>(null);
    const [error, setError] = useState('');

    // 2. Aquí va la lógica derivada (los filter)
    const solicitudesNuevas = applications.filter(
        (app) => app.estado === 'Inicial' || app.estado === 'En estudio'
    );

    const solicitudesGestionadas = applications.filter(
        (app) => app.estado === 'Aprobado' || app.estado === 'Negado'
    );

    // 3. Aquí van los useEffect y las funciones
    useEffect(() => {
        const unsubscribe = subscribeToCreditApplications((data) => {
            setApplications(data);
            setError('');
        }, (reason) => {
            setError(reason instanceof Error ? reason.message : 'No se pudieron cargar las solicitudes.');
        });
        return () => unsubscribe();
    }, []);

    const handleChangeEstado = async (id: string | number, nuevoEstado: CreditApplication['estado']) => {
        if (nuevoEstado === 'Negado') {
            setNegatingApplication(id);
            return;
        }

        try {
            await updateCreditApplication(id, { estado: nuevoEstado });
            
        } catch (error) {
            console.error("Error al cambiar el estado:", error);
            setError(error instanceof Error ? error.message : 'No se pudo actualizar el estado.');
        }
    };

    const handleConfirmNegacion = async (razon: string) => {
        if (negatingApplication === null) return;

        try {
            await updateCreditApplication(negatingApplication, {
                estado: 'Negado',
                razonNegacion: razon
            });            
            setNegatingApplication(null);
        } catch (error) {
            console.error("Error al negar la solicitud:", error);
            setError(error instanceof Error ? error.message : 'No se pudo negar la solicitud.');
        }
    };

    // 4. Aquí va el return
        return {
        solicitudesNuevas,
        solicitudesGestionadas,
        applications,
        error,
        deletingApplication,
        setDeletingApplication,
        viewingApplication,
        setViewingApplication,
        negatingApplication,
        setNegatingApplication,
        handleChangeEstado,
        handleConfirmNegacion,
        deleteCreditApplication
    };
};