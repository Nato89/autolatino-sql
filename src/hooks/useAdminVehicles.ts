import { useState } from 'react';
import { deleteVehicle } from '../services/vehicleService';
import { useVehicles } from '../context/VehicleContext';

export const useAdminVehicles = () => {
    const { vehicles, loading, error } = useVehicles();
    const [editingVehicle, setEditingVehicle] = useState<string | number | null>(null);
    const [deletingVehicle, setDeletingVehicle] = useState<string | number | null>(null);
    const [showAddModal, setShowAddModal] = useState(false);

    const handleDelete = async () => {
        if (deletingVehicle !== null) {
            try {
                await deleteVehicle(deletingVehicle);
                setDeletingVehicle(null);
            } catch (error) {
                console.error("Error al eliminar:", error);
                window.alert(error instanceof Error ? error.message : 'No se pudo eliminar el vehículo.');
            }
        }
    };

    return {
        vehicles,
        loading,
        error,
        editingVehicle,
        setEditingVehicle,
        deletingVehicle,
        setDeletingVehicle,
        showAddModal,
        setShowAddModal,
        handleDelete, 
        deleteVehicle 
    };
};