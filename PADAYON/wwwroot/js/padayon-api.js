window.PadayonApi = {
    async request(url, options = {}) {
        const headers = new Headers(options.headers || {});
        headers.set('Accept', 'application/json');
        if (options.body !== undefined) {
            headers.set('Content-Type', 'application/json');
        }

        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
        if (token && options.method && options.method.toUpperCase() !== 'GET') {
            headers.set('RequestVerificationToken', token);
        }

        const response = await fetch(url, { ...options, headers });
        if (!response.ok) {
            let message = `Request failed (${response.status}).`;
            if (response.status === 401 || response.status === 403) {
                message = 'Your session does not allow this action. Please sign in again if needed.';
            } else {
                try {
                    const problem = await response.json();
                    message = problem.detail || problem.title || message;
                } catch {
                    // Keep the HTTP status when the server did not return JSON.
                }
            }
            throw new Error(message);
        }

        if (response.status === 204) {
            return null;
        }

        const contentType = response.headers.get('content-type') || '';
        if (!contentType.includes('application/json')) {
            throw new Error('The server returned an unexpected response. Please sign in again.');
        }
        return response.json();
    }
};
