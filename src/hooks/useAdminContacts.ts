import { useState, useEffect } from 'react';
import { subscribeToContacts, deleteContact } from '../services/clientService';
import type { Contact } from '../types/contact';

export const useAdminContacts = () => {
    const [clientList, setClientList] = useState<Contact[]>([]);
    const [deletingContactId, setDeletingContactId] = useState<number | string | null>(null);
    const [error, setError] = useState('');

    useEffect(() => {
        const unsubscribe = subscribeToContacts((data) => {
            setClientList(data);
            setError('');
        }, (reason) => {
            setError(reason instanceof Error ? reason.message : 'No se pudieron cargar los contactos.');
        });
        return () => unsubscribe();
    }, []);

    const handleDelete = async () => {
        if (deletingContactId !== null) {
            try {
                await deleteContact(deletingContactId);
                setDeletingContactId(null);
            } catch (error) {
                console.error("Error al eliminar el contacto:", error);
                window.alert(error instanceof Error ? error.message : 'No se pudo eliminar el contacto.');
            }
        }
    };

    return {
        clientList,
        error,
        deletingContactId,
        setDeletingContactId,
        handleDelete
    };
};