import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '../../../../environments/environment.deveoplment';
import { LoginRequest } from '../model/login-request';

@Service()
export class AuthService {
    private readonly http = inject(HttpClient);
    readonly baseUrl = environment.apiUrl;

    login(request: LoginRequest) {
        return this.http.post<LoginRequest>(`${this.baseUrl}/auth/login`, request);
    }

}
