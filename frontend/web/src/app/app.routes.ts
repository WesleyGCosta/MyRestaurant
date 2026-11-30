import { Routes } from '@angular/router';
import { LoginPage } from './pages/login/page/login.page';
import { AuthLayout } from './layouts/auth/auth.layout/auth.layout';
import { MainLayout } from './layouts/main/main.layout';
import { Dashboard } from './pages/dashboard/dashboard';
import { authGuard } from './core/guards/auth.guard';
import { Product } from './pages/product/product';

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
        ],
    },
    {
        path: "restaurant", component: MainLayout, canActivate: [authGuard], canActivateChild: [authGuard],
        children: [
            {
                path: "dashboard",
                component: Dashboard
            },
            {
                path: "product",
                component: Product
            }
        ]
    }
];
