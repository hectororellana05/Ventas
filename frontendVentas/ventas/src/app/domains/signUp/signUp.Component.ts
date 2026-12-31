import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { usuario } from "../shared/models/usuario";
import { signUpService } from "./services/signUp.Service";
import { firstValueFrom } from "rxjs";
import { FormsModule } from "@angular/forms";
import { HttpErrorResponse } from "@angular/common/http";
import { inject } from "@angular/core";

@Component({
    'selector' : 'app-signUp',
    'standalone' : true,
    'imports' : [CommonModule, FormsModule],
    'styleUrls' : ['./signUp.Component.css'],
    'templateUrl' : './signUp.Component.html'
})

export default class signUpComponent{
    userName = "";
    password = "";
    invalidoNull = false;
    mensajeNull = "";
    signUpService = inject(signUpService);

    async registro(text : string){
        let user : usuario = {
            'nombreUsuario' : this.userName,
            'Password' : this.password,
            'Rol' : text
        }
        try{
            return await firstValueFrom(await this.signUpService.crearCuenta(user));
        }
        catch(error){
            let er = error as HttpErrorResponse;
            this.mensajeNull = er.message;
            return er;
        }
    }
}