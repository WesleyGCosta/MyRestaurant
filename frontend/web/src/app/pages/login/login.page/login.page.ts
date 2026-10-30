import { Component, signal } from '@angular/core';
import { InputComponent } from '@app/shared/forms/input/input.component';
import { Login, LoginSchema } from '../model/login';
import { form, FormField } from '@angular/forms/signals';
import { ButtonComponent } from '@app/shared/button/button.component';

@Component({
  imports: [InputComponent, FormField, ButtonComponent],
  selector: 'app-login',
  styleUrl: './login.page.scss',
  templateUrl: './login.page.html',
})
export class LoginPage {
  private readonly model = signal<Login>({ email: '', password: '', remember: false });
  protected readonly f = form(this.model, LoginSchema);

}
