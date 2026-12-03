import { Component, inject, Inject, signal } from '@angular/core';
import { InputComponent } from '@app/shared/forms/input/input.component';
import { LoginRequest, LoginSchema } from '../model/login-request';
import { form, FormField } from '@angular/forms/signals';
import { ButtonComponent } from '@app/shared/button/button.component';
import { AuthService } from '@app/core/services/auth.service';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize, firstValueFrom } from 'rxjs';
import { ToastsService } from '@app/core/services/toasts.service';
import { ProblemDetails } from '@app/core/models/problem.details';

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
  private readonly route = inject(ActivatedRoute);

  private readonly model = signal<LoginRequest>({ email: '', password: '', remember: false });
  protected readonly f = form(this.model, LoginSchema);

  protected readonly loading = signal(false);

  protected submit() {
    if (this.f().invalid()) {
      this.f().markAsTouched();
      return;
    }
    this.loading.set(true);

    this.authService.login(this.model()).pipe(
      finalize(() => this.loading.set(false))
    ).subscribe({
      next: (data) => {
        this.authService.setSession(data)
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');

        void this.router.navigateByUrl(returnUrl || 'restaurant/dashboard');
      },
      error: (response) => {
        const problemDetails = response.error as ProblemDetails;
        this.toatsService.error(problemDetails.detail ?? "Erro ao autenticar")
      }
    })
  }
}
