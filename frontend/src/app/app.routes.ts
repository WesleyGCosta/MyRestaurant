import { Routes } from '@angular/router';
import { AUTH_ROUTES } from './features/auth/auth.route';

export const routes: Routes = [
    {
        path: '',
        pathMatch: 'full',
        redirectTo: 'auth/login'
    },
    {
        path: "auth",
        loadComponent: () => import('./layouts/auth/auth-layout.component')
            .then(l => l.AuthLayoutComponent),
        children: AUTH_ROUTES
    },
    {
        path: "admin",
        loadComponent: () => import('./layouts/main/main-layout.component').then(l => l.MainLayoutComponent),
        children: [

        ]
    },
    {
        path: '**',
        redirectTo: 'auth/login'
    }
];
