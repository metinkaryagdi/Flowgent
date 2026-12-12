import { AxiosError, type AxiosAdapter, type AxiosInstance, type InternalAxiosRequestConfig } from 'axios';
import { beforeEach, describe, expect, it, vi } from 'vitest';

type Reply = { status: number; data?: unknown };

/** Routes requests by URL to scripted replies; a URL with several replies answers them in order. */
function scriptedAdapter(script: Record<string, Reply[]>, log: string[]): AxiosAdapter {
    return async (config: InternalAxiosRequestConfig) => {
        const url = config.url ?? '';
        log.push(`${config.method?.toUpperCase()} ${url}`);
        const replies = script[url] ?? [];
        const reply = replies.length > 1 ? replies.shift()! : replies[0] ?? { status: 500 };
        const response = { status: reply.status, statusText: '', data: reply.data, headers: {}, config };
        if (reply.status >= 400) {
            throw new AxiosError(`HTTP ${reply.status}`, 'ERR_BAD_RESPONSE', config, null, response);
        }
        return response;
    };
}

let apiClient: AxiosInstance;
let location: { pathname: string; href: string };
let storage: { removeItem: ReturnType<typeof vi.fn> };

async function loadClient(pathname = '/projects') {
    location = { pathname, href: '' };
    storage = { removeItem: vi.fn() };
    vi.stubGlobal('window', { location });
    vi.stubGlobal('localStorage', storage);
    vi.stubGlobal('BroadcastChannel', undefined);
    vi.resetModules(); // the module keeps refresh state at module level
    apiClient = (await import('./client')).default;
}

describe('apiClient 401 handling', () => {
    beforeEach(async () => {
        await loadClient();
    });

    it('passes non-401 errors through without refreshing', async () => {
        const log: string[] = [];
        apiClient.defaults.adapter = scriptedAdapter({ '/api/v1/issues': [{ status: 500 }] }, log);

        await expect(apiClient.get('/api/v1/issues')).rejects.toMatchObject({ response: { status: 500 } });
        expect(log).toEqual(['GET /api/v1/issues']);
    });

    it('refreshes the session once and retries the original request', async () => {
        const log: string[] = [];
        apiClient.defaults.adapter = scriptedAdapter({
            '/api/v1/issues': [{ status: 401 }, { status: 200, data: ['ok'] }],
            '/api/v1/identity/refresh': [{ status: 200 }],
        }, log);

        const response = await apiClient.get('/api/v1/issues');

        expect(response.data).toEqual(['ok']);
        expect(log).toEqual(['GET /api/v1/issues', 'POST /api/v1/identity/refresh', 'GET /api/v1/issues']);
        expect(location.href).toBe('');
    });

    it('logs the user out when the refresh itself fails', async () => {
        apiClient.defaults.adapter = scriptedAdapter({
            '/api/v1/issues': [{ status: 401 }],
            '/api/v1/identity/refresh': [{ status: 401 }],
        }, []);

        await expect(apiClient.get('/api/v1/issues')).rejects.toBeInstanceOf(AxiosError);
        expect(storage.removeItem).toHaveBeenCalledWith('user');
        expect(storage.removeItem).toHaveBeenCalledWith('roles');
        expect(location.href).toBe('/login');
    });

    it('lets concurrent 401s share a single refresh', async () => {
        const log: string[] = [];
        apiClient.defaults.adapter = scriptedAdapter({
            '/api/v1/issues': [{ status: 401 }, { status: 200, data: 'issues' }],
            '/api/v1/sprints': [{ status: 401 }, { status: 200, data: 'sprints' }],
            '/api/v1/identity/refresh': [{ status: 200 }],
        }, log);

        const [issues, sprints] = await Promise.all([apiClient.get('/api/v1/issues'), apiClient.get('/api/v1/sprints')]);

        expect(issues.data).toBe('issues');
        expect(sprints.data).toBe('sprints');
        expect(log.filter((entry) => entry.endsWith('/refresh'))).toHaveLength(1);
    });

    it('does not try to refresh on the login page', async () => {
        await loadClient('/login');
        const log: string[] = [];
        apiClient.defaults.adapter = scriptedAdapter({ '/api/v1/identity/login': [{ status: 401 }] }, log);

        await expect(apiClient.post('/api/v1/identity/login')).rejects.toBeInstanceOf(AxiosError);
        expect(log).toEqual(['POST /api/v1/identity/login']);
        expect(location.href).toBe('');
    });
});
