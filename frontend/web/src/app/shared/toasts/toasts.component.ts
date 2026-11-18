import { Component, inject } from '@angular/core';
import { ToastsService } from '../../core/services/toasts.service';
import { IconComponent } from '../icons/icon.component';

@Component({
  imports: [IconComponent],
  selector: 'app-toasts',
  styleUrl: './toasts.component.scss',
  templateUrl: './toasts.component.html',
})
export class ToastsComponent {
  private readonly toastsService = inject(ToastsService);
  protected toasts = this.toastsService.messages;


  protected remove(id: string) {
    this.toastsService.remove(id);
  }
}
