import { Component, inject, Inject, signal } from '@angular/core';
import { InputComponent } from '@app/shared/forms/input/input.component';
import { LoginRequest, LoginSchema } from '../model/login-request';
import { form, FormField } from '@angular/forms/signals';
import { ButtonComponent } from '@app/shared/button/button.component';
import { AuthService } from '@app/pages/login/service/auth.service';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { ToastsService } from '@app/core/services/toasts.service';

@Component({
  imports: [InputComponent, FormField, ButtonComponent],
  selector: 'app-login',
  styleUrl: './login.page.scss',
  templateUrl: './login.page.html',
})
export class LoginPage {

  private readonly authService = inject(AuthService);
  private readonly toatsService = inject(ToastsService);
  private readonly router = inject(Router);

  private readonly model = signal<LoginRequest>({ email: '', password: '', remember: false });
  protected readonly f = form(this.model, LoginSchema);

  protected readonly loading = signal(false);

  protected submit() {
    if (this.f().invalid()) {
      this.f().markAsTouched();
      return;
    }
    this.loading.set(true);

    this.authService
      .login(this.model())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: () => this.router.navigate(['/dashboard']),
      });
  }
}
