import { Routes } from '@angular/router';

import { AuthLayout } from './layouts/auth/auth.layout/auth.layout';
import { MainLayout } from './layouts/main/main.layout';

import { authGuard } from './core/guards/auth.guard';
import { LoginPage } from './features/login/page/login.page';
import { Dashboard } from './features/dashboard/page/dashboard';
import { Product } from './features/product/pages/list/product';
import { ProductCreate } from './features/product/pages/create/product.create';
import { ProductEdit } from './features/product/pages/edit/product.edit';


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
                children: [
                    { path: "", component: Product },
                    { path: "create", component: ProductCreate },
                    { path: "edit/:id", component: ProductEdit }
                ]
            }
        ]
    }
];
