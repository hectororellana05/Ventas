import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { firstValueFrom } from "rxjs";
import { sideMenuComponent } from "../shared/components/sideMenu/sideMenu.Component";
import { FormsModule } from "@angular/forms";
import { inject } from "@angular/core";
import { productoFormService } from "./services/productoForm.Service";
import { ProductoDto } from "../shared/models/productoDto";
import { HttpErrorResponse } from "@angular/common/http";
import { AtributoDto } from "../shared/models/AtributoDto";
import { addValorDto } from "../shared/models/addValorDto";
@Component({
    'selector' : 'productoForm',
    'imports' : [CommonModule, FormsModule, sideMenuComponent],
    'templateUrl' : './productoForm.Component.html',
    'styleUrls' : ['./productoForm.Component.css'],
    'standalone' : true
})

export default class productoFormComponent{
    nombre = "";
    precioUnitario = "";
    cantidadAtributos = [0];
    //para obtener los datos de los inputs para atributos
    atribs : Map<number, AtributoDto> = new Map();
    //para obtener los datos de los inputs para valores
    vals : Map<number, string> = new Map();
    tipos : Map<number, string> = new Map();
    categoria = "";
    cantidad = 1;
    errorStage = false;
    errorMessage = "";
    productoFormService = inject(productoFormService);

    agregar(){
        this.cantidadAtributos.push(this.cantidadAtributos[this.cantidadAtributos.length - 1] + 1);
        this.atribs.set((this.cantidadAtributos[this.cantidadAtributos.length - 1]), {nombre : "", tipoDato : ""});
        this.vals.set((this.cantidadAtributos[this.cantidadAtributos.length - 1]), "");
        this.tipos.set((this.cantidadAtributos[this.cantidadAtributos.length - 1]), "");
    }

    async addProducto(form : HTMLFormElement){
        let img = form.children[1].children[0].children[2] as HTMLInputElement;
        let field = img.files?.[0];
        let atributos : AtributoDto[] = [];
        let valores : string[] = [];
        let producto = new FormData();
        producto.append("nombre", this.nombre);
        producto.append("precioUnitario", this.precioUnitario);
        producto.append("cantidad", this.cantidad.toString());
        producto.append("categoria", this.categoria);
        producto.append("imagen", (field as File));
        this.atribs.forEach(x =>{
            atributos.push(x)
        });
        try{
            let resp = await firstValueFrom(await this.productoFormService.addProducto(producto));
            if(this.cantidadAtributos.length > 0){
                let respAtributos = await firstValueFrom(await this.productoFormService.addAtributos(atributos));
                this.vals.forEach(x => {
                    valores.push(x);
                });
                let addValor : addValorDto = {
                    'Valores' : valores,
                    'Atributos' : respAtributos
                };
                let respValores = await firstValueFrom(await this.productoFormService.addValores(addValor));
                window.location.reload();
            }
        }
        catch(error){
            this.errorStage = true;
            this.errorMessage = (error as HttpErrorResponse).message;
            alert(this.errorMessage);
        }
    }

    cambiarTexto(lbl : HTMLLabelElement, inp : HTMLInputElement){
        let label = inp.files?.[0].name;
        lbl.textContent = (label as string);
    }

    addTipo(ev : Event){
        let tag = ev.target as HTMLInputElement;
        let element = this.atribs.get(parseInt(tag.getAttribute('data-id') as string)) as AtributoDto;
        element.nombre = tag.value;
    }

    addAtributo(ev : Event, dato : string){
        let tag = ev.target as HTMLInputElement;
        let element = this.atribs.get(parseInt(tag.getAttribute('data-id') as string)) as AtributoDto;
        element.nombre = tag.value;
    }

    addValor(ev : Event){
        let tag = ev.target as HTMLInputElement;
        this.vals.set(parseInt(tag.getAttribute('data-id') as string), tag.value);
    }
}