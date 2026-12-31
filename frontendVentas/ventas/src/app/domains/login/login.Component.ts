import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { loginService } from "./services/login.Service";
import { usuario } from "../shared/models/usuario";
import { firstValueFrom } from "rxjs";
import { inject } from "@angular/core";
import { HttpErrorResponse } from "@angular/common/http";
@Component({
    'selector' : 'login',
    'templateUrl' : './login.Component.html',
    'standalone' : true,
    'styleUrls' : ['./login.Component.css'],
    'imports' : [CommonModule, FormsModule]
})

export default class loginComponent{
    nombre = "";
    password = "";
    invalido = false;
    mensaje = "";
    login = inject(loginService);

    registrar(){
        window.location.href = "/registrarse/";
    }
    async enviar(){
        let user : usuario = {
            'nombreUsuario' : this.nombre,
            'Password' : this.password,
            'Rol' : ''
        };
        try{
            let resp = await firstValueFrom(this.login.iniciar(user));
            window.location.href = "/inicio/";
        }
        catch(error){
            let er = error as HttpErrorResponse;
            this.invalido = true;
            this.mensaje = er.error;
        }
    }
}