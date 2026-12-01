import { apiFetch, apiJson, notifyApiResourceChanged, subscribeToApiResource } from './apiClient';
import type { Contact } from '../types/contact';

export const addContact = async (contactData: Omit<Contact, 'id'>) => {
    const contact = await apiJson<Contact>('/api/contacts', {
        method: 'POST',
        body: JSON.stringify(contactData),
    });
    notifyApiResourceChanged('contacts');
    return contact.id;
};

export const subscribeToContacts = (
    callback: (contacts: Contact[]) => void,
    onError?: (error: unknown) => void,
) => {
    return subscribeToApiResource<Contact[]>('contacts', '/api/contacts', callback, true, onError);
};

export const deleteContact = async (id: string | number) => {
    await apiFetch(`/api/contacts/${encodeURIComponent(id)}`, { method: 'DELETE' }, true);
    notifyApiResourceChanged('contacts');
};