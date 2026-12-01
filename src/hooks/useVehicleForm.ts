import { useState } from 'react';
import { addVehicle } from '../services/vehicleService';
import { uploadPublicImage } from '../services/cloudinaryService';
import type { VehicleWritePayload } from '../types/vehicle';

export const useVehicleForm = (onClose: () => void) => {
    // 1. Aquí van los estados
    const [formData, setFormData] = useState({
        brand: '',
        model: '',
        year: '',
        price: '',
        km: '',
        transmission: '',
        features: '',
    });
    const [files, setFiles] = useState<File[]>([]); 
    const [loading, setLoading] = useState(false);
    const [saveError, setSaveError] = useState('');

    // 2. Aquí van las funciones (handleChange y handleSave)
    const handleChange = (field: string, value: string) => {
        setFormData((prev) => ({
            ...prev,
            [field]: value,
        }));
    };    

    const handleSave = async () => {
        try {
            setLoading(true);
            setSaveError('');
            if (files.length < 1 || files.length > 5) {
                throw new Error('Selecciona entre una y cinco imágenes JPG o PNG.');
            }

            const imageUrls: string[] = [];
            for (const file of files) {
                imageUrls.push(await uploadPublicImage(file));
            }

            const vehiclePayload: VehicleWritePayload = {
                brand: formData.brand,
                model: formData.model,
                year: Number(formData.year),
                price: Number(formData.price),
                km: Number(formData.km),
                transmission: formData.transmission,
                features: formData.features,
                images: imageUrls
            };

            await addVehicle(vehiclePayload);
            onClose();
        } catch (error) {
            console.error('Error al guardar el vehículo:', error);
            setSaveError(error instanceof Error ? error.message : 'No se pudo guardar el vehículo.');
        } finally {
            setLoading(false);
        }
    };

    // 3. Aquí va el return
    return {
        formData,
        handleChange,
        files,
        setFiles,
        loading,
        saveError,
        handleSave
    };
};