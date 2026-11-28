import { Component } from '@angular/core';
import { ToastsComponent } from '@app/shared/toasts/toasts.component';
import { RouterOutlet } from '@angular/router';
import { Header } from '@app/shared/header/header';


@Component({
  imports: [ToastsComponent, RouterOutlet, Header],
  selector: 'app-main',
  styleUrl: './main.layout.css',
  templateUrl: './main.layout.html',
})
export class MainLayout { }
