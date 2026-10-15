

export const AUTH_ROUTES = [
    {
        path: 'login',
        loadComponent: () =>
            import("./pages/admin/admin.component")
                .then(t => t.AdminComponent)
    }
]