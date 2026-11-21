import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { environment } from '../../../environments/environment.deveoplment';
import { LoginRequest } from '../../pages/login/model/login-request';
import { AuthSession } from '@app/pages/login/model/login-response';

@Service()
export class AuthService {
    private readonly http = inject(HttpClient);
    private readonly baseUrl = environment.apiUrl;
    private readonly currentUserToken = signal<AuthSession | null>(null);
    private readonly keyStorage = "auth_token";

    login(request: LoginRequest) {
        return this.http.post<AuthSession>(`${this.baseUrl}/auth/login`, request);
    }

    saveToken(loginResponse: AuthSession) {
        this.currentUserToken.set(loginResponse)
        localStorage.setItem(this.keyStorage, JSON.stringify(loginResponse));
    }

    isAuthenticated(): boolean {
        const session = localStorage.getItem(this.keyStorage);

        if (!session) return false;

        let authSession = JSON.parse(session) as AuthSession
        const isExpired = new Date(authSession.expiresAt).getTime() <= Date.now();

        if (isExpired) {
            localStorage.removeItem(this.keyStorage);
            return false;
        }

        return !!authSession.token;
    }

    getToken(): string | undefined {
        return this.currentUserToken()?.token;
    }
}
