import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: "auth",
        loadComponent: () => import('./layouts/auth/auth-layout.component')
            .then(l => l.AuthLayoutComponent),
        loadChildren: () => import('./features/auth/auth.route')
            .then(l => l.AUTH_ROUTES)
    },
];
