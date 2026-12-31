import { HttpClient, HttpHeaders } from "@angular/common/http";
import { firstValueFrom, tap } from "rxjs";
import { Injectable } from "@angular/core";
import { usuario } from "../../shared/models/usuario";
import { Token } from "../../shared/models/token";

@Injectable({
    providedIn: 'root'
})

export class loginService{
    private readonly Tok = 'token';
    constructor(private http: HttpClient){}

    iniciar(user : usuario){
        let url= "https://localhost:7290/login";
        let header = new HttpHeaders({
            'Content-Type' : 'application/json'
        });
        return this.http.post<Token>(url,user,{
            headers : header,
            withCredentials : true
        }).pipe(tap(res => localStorage.setItem(this.Tok, res.code)));
    }

    logout() {
        localStorage.removeItem(this.Tok);
    }

    getToken(){
        return localStorage.getItem(this.Tok);
    }

    isLoggedIn(): boolean {
        const token = this.getToken();
        if (!token) return false;
        const payload = JSON.parse(atob(token.split('.')[1]));
        return payload.exp * 1000 > Date.now(); // verifica que no haya expirado
    }

    getRol(): string | null {
        const token = this.getToken();
        if (!token) return null;
        const payload = JSON.parse(atob(token.split('.')[1]));
        // según cómo generes el claim en .NET, puede llamarse "role" o el URI largo de ClaimTypes.Role
        return payload['rol'] ?? payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ?? null;
    }
}