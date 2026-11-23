import { Component } from '@angular/core';
import { ToastsComponent } from '@app/shared/toasts/toasts.component';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [ToastsComponent, RouterOutlet],
  selector: 'app-main',
  styleUrl: './main.layout.css',
  templateUrl: './main.layout.html',
})
export class MainLayout { }
