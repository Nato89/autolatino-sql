import { apiFetch, apiJson } from './apiClient';
import type { CreditApplicationFile } from '../types/credit';

interface CreditUploadResponse extends CreditApplicationFile {}

interface VehicleUploadResponse {
    secure_url: string;
}

export const uploadImage = async (file: File): Promise<CreditApplicationFile> => {
    const formData = new FormData();
    formData.append('file', file);
    return apiJson<CreditUploadResponse>('/api/upload/cedula', {
        method: 'POST',
        body: formData,
    });
};

export const uploadPublicImage = async (file: File): Promise<string> => {
    const formData = new FormData();
    formData.append('file', file);
    const data = await apiJson<VehicleUploadResponse>('/api/upload/vehiculo', {
        method: 'POST',
        body: formData,
    }, true);
    return data.secure_url;
};

export const deletePublicImage = async (imageUrl: string): Promise<void> => {
    await apiFetch('/api/delete', {
        method: 'POST',
        body: JSON.stringify({
            publicId: imageUrl,
            resourceType: 'image',
            isPrivate: false,
        }),
    }, true);
};

export const deleteCreditFile = async (file: CreditApplicationFile): Promise<void> => {
    await apiFetch('/api/delete', {
        method: 'POST',
        body: JSON.stringify({
            publicId: file.publicId,
            resourceType: file.resourceType,
            isPrivate: true,
        }),
    }, true);
};

export const getCreditFileUrl = async (file: CreditApplicationFile): Promise<string> => {
    const params = new URLSearchParams({
        publicId: file.publicId,
        resourceType: file.resourceType,
    });
    const response = await apiJson<{ url: string }>(`/api/cedula-url?${params}`, {}, true);
    return response.url;
};

export const downloadCreditFile = async (file: CreditApplicationFile): Promise<void> => {
    const params = new URLSearchParams({
        publicId: file.publicId,
        resourceType: file.resourceType,
    });
    const response = await apiFetch(`/api/download?${params}`, {}, true);
    const blob = await response.blob();
    const objectUrl = URL.createObjectURL(blob);
    let filename = file.publicId.split('/').pop() || 'documento';
    if (!filename.includes('.')) {
        filename += blob.type === 'application/pdf'
            ? '.pdf'
            : blob.type === 'image/png'
                ? '.png'
                : '.jpg';
    }
    const link = document.createElement('a');
    link.href = objectUrl;
    link.download = filename;
    document.body.append(link);
    link.click();
    link.remove();
    window.setTimeout(() => URL.revokeObjectURL(objectUrl), 1000);
};
