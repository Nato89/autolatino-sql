import { auth } from '../firebase';

const API_URL = import.meta.env.VITE_API_URL?.replace(/\/+$/, '');
const RESOURCE_CHANGED_EVENT = 'autolatino:api-resource-changed';
const POLL_INTERVAL_MS = 30_000;

export class ApiError extends Error {
    public readonly status: number;

    constructor(status: number, message: string) {
        super(message);
        this.name = 'ApiError';
        this.status = status;
    }
}

export const apiFetch = async (
    path: string,
    init: RequestInit = {},
    authenticated = false,
): Promise<Response> => {
    if (!API_URL) {
        throw new Error('Falta VITE_API_URL para conectar con el backend.');
    }

    const headers = new Headers(init.headers);
    if (init.body && !(init.body instanceof FormData) && !headers.has('Content-Type')) {
        headers.set('Content-Type', 'application/json');
    }

    if (authenticated) {
        if (!auth.currentUser) await auth.authStateReady();
        const user = auth.currentUser;
        if (!user) {
            throw new Error('Debes iniciar sesión para realizar esta operación.');
        }
        headers.set('Authorization', `Bearer ${await user.getIdToken()}`);
    }

    const response = await fetch(`${API_URL}${path}`, { ...init, headers });
    if (!response.ok) {
        const responseBody = await response.text();
        let message = responseBody || `La solicitud falló (${response.status}).`;

        if (responseBody) {
            try {
                const problem: unknown = JSON.parse(responseBody);
                if (typeof problem === 'object' && problem !== null) {
                    const detail = 'detail' in problem ? problem.detail : undefined;
                    const title = 'title' in problem ? problem.title : undefined;
                    if (typeof detail === 'string') message = detail;
                    else if (typeof title === 'string') message = title;
                }
            } catch (error) {
                if (!(error instanceof SyntaxError)) throw error;
            }
        }

        if (response.status === 401) {
            throw new ApiError(
                response.status,
                'Tu sesión no está iniciada o ha vencido. Inicia sesión e inténtalo de nuevo.',
            );
        }
        if (response.status === 403) {
            throw new ApiError(response.status, 'Esta cuenta no tiene permisos de administrador.');
        }
        throw new ApiError(response.status, message);
    }

    return response;
};

export const apiJson = async <T>(
    path: string,
    init: RequestInit = {},
    authenticated = false,
): Promise<T> => {
    const response = await apiFetch(path, init, authenticated);
    return await response.json() as T;
};

export const notifyApiResourceChanged = (resource: string): void => {
    window.dispatchEvent(new CustomEvent(RESOURCE_CHANGED_EVENT, { detail: resource }));
};

export const subscribeToApiResource = <T>(
    resource: string,
    path: string,
    callback: (data: T) => void,
    authenticated = false,
    onError?: (error: unknown) => void,
): (() => void) => {
    let active = true;
    let loading = false;
    let lastResponse = '';

    const refresh = async (): Promise<void> => {
        if (!active || loading) return;
        loading = true;
        try {
            const data = await apiJson<T>(path, {}, authenticated);
            if (!active) return;
            const serialized = JSON.stringify(data);
            if (serialized !== lastResponse) {
                lastResponse = serialized;
                callback(data);
            }
        } catch (error) {
            if (active) {
                console.error(`Error al cargar ${resource}:`, error);
                onError?.(error);
            }
        } finally {
            loading = false;
        }
    };

    const onResourceChanged = (event: Event): void => {
        if (event instanceof CustomEvent && event.detail === resource) void refresh();
    };
    const onWindowFocus = (): void => void refresh();

    window.addEventListener(RESOURCE_CHANGED_EVENT, onResourceChanged);
    window.addEventListener('focus', onWindowFocus);
    const intervalId = window.setInterval(() => void refresh(), POLL_INTERVAL_MS);
    void refresh();

    return () => {
        active = false;
        window.clearInterval(intervalId);
        window.removeEventListener(RESOURCE_CHANGED_EVENT, onResourceChanged);
        window.removeEventListener('focus', onWindowFocus);
    };
};
