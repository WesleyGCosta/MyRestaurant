import { Routes } from '@angular/router';
import { LoginPage } from './pages/login/login.page/login.page';
import { AuthLayout } from './layouts/auth/auth.layout/auth.layout';

export const routes: Routes = [
    {
        path: "", redirectTo: "auth/login", pathMatch: 'full'
    },
    {
        path: "auth", component: AuthLayout,
        children: [
            {
                path: "login", component: LoginPage
            }
        ]
    }
];
