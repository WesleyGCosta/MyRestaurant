import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { environment } from '../../../environments/environment.deveoplment';
import { LoginRequest } from '../../pages/login/model/login-request';
import { LoginResponse } from '@app/pages/login/model/login-response';

@Service()
export class AuthService {
    private readonly http = inject(HttpClient);
    private readonly baseUrl = environment.apiUrl;
    private readonly currentUserToken = signal<LoginResponse | null>(null);

    login(request: LoginRequest) {
        return this.http.post<LoginResponse>(`${this.baseUrl}/auth/login`, request);
    }

    saveToken(loginResponse: LoginResponse) {
        this.currentUserToken.set(loginResponse)
        localStorage.setItem('auth_token', JSON.stringify(loginResponse));
    }

    getToken(): string | undefined {
        return this.currentUserToken()?.token;
    }
}
