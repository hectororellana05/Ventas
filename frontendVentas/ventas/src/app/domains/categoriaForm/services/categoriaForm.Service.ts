import { Injectable } from "@angular/core";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { firstValueFrom } from "rxjs";
import { Token } from "../../shared/models/token";
import { Categoria } from "../../shared/models/categoria";
import { categoriaDto } from "../../shared/models/categoriaDto";

@Injectable({
    providedIn : 'root'
})

export class categoriaFormService {
    constructor(private http: HttpClient){}
    url = "https://localhost:7290/api/Categoria/category/";

    async agregarCategoria(categoria : categoriaDto, token : string){
        let header = new HttpHeaders({
            'Content-Type' : 'application/json',
            'Authorization' : `Bearer ${token}`
        });
        return this.http.post<Categoria>(this.url, categoria, {
            headers : header,
            withCredentials : true
        });
    }
}