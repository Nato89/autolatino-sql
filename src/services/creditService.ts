import {
    apiFetch,
    apiJson,
    notifyApiResourceChanged,
    subscribeToApiResource,
} from './apiClient';
import { deleteCreditFile } from './cloudinaryService';
import type {
    CreditApplication,
    CreditApplicationCreatePayload,
    CreditApplicationStatus,
} from '../types/credit';

export const addCreditApplication = async (
    applicationData: CreditApplicationCreatePayload,
): Promise<string> => {
    const application = await apiJson<CreditApplication>('/api/credit-applications', {
        method: 'POST',
        body: JSON.stringify(applicationData),
    });
    notifyApiResourceChanged('credit-applications');
    return application.id;
};

export const getCreditApplications = async (): Promise<CreditApplication[]> => {
    return apiJson<CreditApplication[]>('/api/credit-applications', {}, true);
};

export const subscribeToCreditApplications = (
    callback: (applications: CreditApplication[]) => void,
    onError?: (error: unknown) => void,
) => {
    return subscribeToApiResource<CreditApplication[]>(
        'credit-applications',
        '/api/credit-applications',
        callback,
        true,
        onError,
    );
};

export const getCreditApplicationStatus = async (cedula: string): Promise<CreditApplicationStatus> => {
    const params = new URLSearchParams({ cedula });
    return apiJson<CreditApplicationStatus>(`/api/credit-applications/status?${params}`);
};

export const updateCreditApplication = async (
    id: string | number,
    applicationData: Pick<CreditApplication, 'estado'> & Pick<CreditApplication, 'razonNegacion'>,
): Promise<CreditApplication> => {
    const application = await apiJson<CreditApplication>(
        `/api/credit-applications/${encodeURIComponent(id)}`,
        {
            method: 'PUT',
            body: JSON.stringify(applicationData),
        },
        true,
    );
    notifyApiResourceChanged('credit-applications');
    return application;
};

export const deleteCreditApplication = async (id: string | number): Promise<void> => {
    const application = await apiJson<CreditApplication>(
        `/api/credit-applications/${encodeURIComponent(id)}`,
        {},
        true,
    );

    for (const file of application.archivos) {
        await deleteCreditFile(file);
    }

    await apiFetch(
        `/api/credit-applications/${encodeURIComponent(id)}`,
        { method: 'DELETE' },
        true,
    );
    notifyApiResourceChanged('credit-applications');
};
