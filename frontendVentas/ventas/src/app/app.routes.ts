import { Routes } from '@angular/router';
import { layoutComponent } from './domains/shared/components/layout/layout.Component';
import { authGuard } from './domains/shared/guards/auth.guard';
import { rolGuard } from './domains/shared/guards/auth.guard';

export const routes: Routes = [
    {
        path : '',
        component : layoutComponent,
        children : [
            {
                path : 'registrarse',
                loadComponent: () => import('./domains/signUp/signUp.Component')
            },
            {
                path : 'login',
                loadComponent: () => import('./domains/login/login.Component')
            },
            {
                path: 'inicio',
                loadComponent: () => import('./domains/principal/principal.Component'),
                canActivate : [authGuard]
            },
            {
                path : 'categoryForm',
                loadComponent: () => import('./domains/categoriaForm/categoriaForm.Component')
            },
            {
                path : 'productoForm',
                loadComponent: () => import('./domains/productoForm/productoForm.Component')
            }
        ]
    },
    {
        path : "**",
        component : layoutComponent
    }
];
