import { HttpClient, HttpErrorResponse, HttpHeaders } from "@angular/common/http";
import { usuario } from "../../shared/models/usuario";
import { Injectable } from "@angular/core";
import { usuarioDto } from "../../shared/models/usuarioDto";
import { firstValueFrom } from "rxjs";

@Injectable({
    providedIn : "root"
})

export class signUpService{
    constructor(private http : HttpClient){}

    async crearCuenta(user : usuario){
        let url = "https://localhost:7290/registrarse";
        let header = new HttpHeaders({
            'Content-Type' : 'application/json',
        });
        return this.http.post<usuarioDto>(url, user, {
            headers : header,
            withCredentials : true,
            observe : 'response'
        });
    }
}