import { useState } from 'react';
import { getCreditApplicationStatus } from '../services/creditService';
import { ApiError } from '../services/apiClient';
import type { CreditApplicationStatus } from '../types/credit';

export const useCreditStatus = (onClose: () => void) => {
    const [cedulaInput, setCedulaInput] = useState('');
    const [foundApp, setFoundApp] = useState<CreditApplicationStatus | null>(null);
    const [errorMsg, setErrorMsg] = useState('');
    const [loading, setLoading] = useState(false);

    const handleBuscar = async (e: React.SyntheticEvent<HTMLFormElement>) => {
        e.preventDefault();
        setErrorMsg('');
        setFoundApp(null);

        const trimmedCedula = cedulaInput.trim();
        if (!trimmedCedula) {
            setErrorMsg('Por favor ingresa un número de documento válido.');
            return;
        }

        setLoading(true);
        try {
            setFoundApp(await getCreditApplicationStatus(trimmedCedula));
        } catch (error) {
            setErrorMsg(
                error instanceof ApiError && error.status === 404
                    ? 'No se encontró ninguna solicitud registrada con este número de cédula.'
                    : error instanceof Error
                        ? error.message
                        : 'No se pudo consultar el estado. Inténtalo de nuevo.',
            );
        } finally {
            setLoading(false);
        }
    };

    const handleCloseModal = () => {
        setCedulaInput('');
        setFoundApp(null);
        setErrorMsg('');
        onClose();
    };

    // Retorna clase solo si es aprobado o negado; deja el color original para los demás
    const getStatusClass = (estado: string) => {
        const est = estado.toLowerCase().trim();
        if (est === 'aprobado') return 'statusAprobado'; 
        if (est === 'negado') return 'statusNegado';     
        return ''; 
    };

    return {
        cedulaInput,
        setCedulaInput,
        foundApp,
        errorMsg,
        loading,
        handleBuscar,
        handleCloseModal,
        getStatusClass,
    };
};