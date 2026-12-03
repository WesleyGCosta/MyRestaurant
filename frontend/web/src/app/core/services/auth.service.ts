import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { environment } from '../../../environments/environment.deveoplment';
import { AuthSession } from '@app/features/login/model/login-response';
import { LoginRequest } from '@app/features/login/model/login-request';


interface JwtPayload {
    exp?: number;
    name?: string;
}

@Service()
export class AuthService {
    private readonly http = inject(HttpClient);
    private readonly baseUrl = environment.apiUrl;
    private readonly currentSession = signal<AuthSession | null>(null);
    readonly session = this.currentSession.asReadonly();

    login(request: LoginRequest) {
        return this.http.post<AuthSession>(`${this.baseUrl}/auth/login`, request);
    }

    setSession(loginResponse: AuthSession) {
        this.currentSession.set(loginResponse)
    }

    clearSession() {
        this.currentSession.set(null);
    }

    isAuthenticated(): boolean {
        const token = this.getToken();
        if (!token) return false;

        const payload = this.decodeJwtPayload(token);

        if (!payload?.exp) return false;

        return Date.now() < payload?.exp * 1000;
    }

    getToken(): string | null {
        return this.currentSession()?.token ?? null;
    }

    getName(): string | null {
        return this.currentSession()?.name ?? null;
    }


    private decodeJwtPayload(token: string): JwtPayload | null {
        const parts = token.split('.');

        if (parts.length !== 3) return null;

        try {
            const base64Url = parts[1];
            const base64 = base64Url.replaceAll("-", '+').replace(/_/g, '/');
            const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '=');
            return JSON.parse(atob(padded)) as JwtPayload;
        }
        catch {
            return null;
        }
    }
}
