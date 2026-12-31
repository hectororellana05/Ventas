import { loginService } from "../../login/services/login.Service";
import { CanActivateFn, Router } from '@angular/router';
import { inject } from "@angular/core";

export const authGuard : CanActivateFn = () => {
    const auth = inject(loginService);
    const router = inject(Router);

    if (auth.isLoggedIn()) return true;
    return router.createUrlTree(['/inicio']);
};

export const rolGuard = (roles: string[]): CanActivateFn => () =>{
    const auth = inject(loginService);
    const router = inject(Router);
    const rol = auth.getRol();

    if(auth.isLoggedIn() && rol && roles.includes(rol)) return true;
    return router.createUrlTree(['/inicio']);
}