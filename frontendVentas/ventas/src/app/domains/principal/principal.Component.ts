import { Component } from "@angular/core";
import { CommonModule } from "@angular/common";
import { sideMenuComponent } from "../shared/components/sideMenu/sideMenu.Component";

@Component({
    'selector' : 'app-principal',
    'imports' : [CommonModule, sideMenuComponent],
    'templateUrl' : './principal.Component.html',
    'styleUrls' : ['./principal.Component.css'],
    'standalone' : true
})

export default class principalComponent{
    
}