import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ToastsComponent } from '@app/shared/toasts/toasts.component';


@Component({
  imports: [RouterOutlet, ToastsComponent],
  selector: 'app-auth.layout',
  styleUrl: './auth.layout.scss',
  templateUrl: './auth.layout.html',
})
export class AuthLayout { }
