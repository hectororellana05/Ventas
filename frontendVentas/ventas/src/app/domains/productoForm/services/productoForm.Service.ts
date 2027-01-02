import { HttpClient, HttpHeaders } from "@angular/common/http";
import { ProductoDto } from "../../shared/models/productoDto";
import { Injectable } from "@angular/core";
import { Producto } from "../../shared/models/producto";
import { Atributo } from "../../shared/models/atributo";
import { Valor } from "../../shared/models/valor";
import { addValorDto } from "../../shared/models/addValorDto";
import { AtributoDto } from "../../shared/models/AtributoDto";

@Injectable({
    providedIn : 'root'
})

export class productoFormService{
    constructor(private http : HttpClient){

    }

    async addProducto(producto : FormData){
        let url = "https://localhost:7290/api/Producto/";
        let resp = this.http.post<Producto>(url, producto);
        return resp;
    }

    async addAtributos(atributos : AtributoDto[]){
        let url = "https://localhost:7290/api/Producto/atributos";
        let header = new HttpHeaders({
            'Content-Type' : 'application/json'
        });
        let resp = this.http.post<Atributo[]>(url, atributos, {
            headers : header,
            withCredentials : true
        });
        return resp;
    }

    async addValores(valores : addValorDto){
        let url = "https://localhost:7290/api/Producto/valores";
        let header = new HttpHeaders({
            'Content-Type' : 'application/json'
        });
        let resp = this.http.post<Valor[]>(url, valores, {
            headers : header,
            withCredentials : true
        });
        return resp;
    }
}