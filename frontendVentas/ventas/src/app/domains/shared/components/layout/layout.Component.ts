import { CommonModule } from "@angular/common";
import { Component } from "@angular/core";
import { RouterModule, RouterOutlet } from "@angular/router";
import { footerComponent } from "../footer/footer.Component";

@Component({
    'selector' : "app-layout",
    'imports' : [footerComponent, CommonModule,RouterModule, RouterOutlet],
    'templateUrl' : './layout.Component.html',
    'standalone' : true
})

export class layoutComponent{

} 