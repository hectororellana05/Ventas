import { Component } from "@angular/core";
import { CommonModule } from "@angular/common";
import { firstValueFrom } from "rxjs";
import { sideMenuComponent } from "../shared/components/sideMenu/sideMenu.Component";
import { FormsModule } from "@angular/forms";
import { categoriaFormService } from "./services/categoriaForm.Service";
import { inject } from "@angular/core";
import { categoriaDto } from "../shared/models/categoriaDto";
import { HttpErrorResponse } from "@angular/common/http";

@Component({
    'selector' : 'formCategoria',
    'imports' : [CommonModule, sideMenuComponent, FormsModule],
    'templateUrl' : './categoriaForm.Component.html',
    'styleUrls' : ['./categoriaForm.Component.css'],
    'standalone' : true
})

export default class categoriaFormComponent{
    categoriaService = inject(categoriaFormService);
    nombre = "";
    subcategoria = "";
    descripcion = "";
    error = false;
    errorMessage = "";

    async agregar(){
        let categoria : categoriaDto = {
            nombre : this.nombre,
            subCategoria : this.subcategoria,
            descripcion : this.descripcion
        };
        alert(this.nombre);
        alert(this.subcategoria);
        alert(this.descripcion);
        let tok = localStorage.getItem('token');
        try{
            let data = await firstValueFrom(await this.categoriaService.agregarCategoria(categoria, (tok) as string));
            alert(data);
            window.location.reload();
        }
        catch(error){
            let err = error as HttpErrorResponse;
            this.error = true;
            this.errorMessage = err.message;
        }
    }
}