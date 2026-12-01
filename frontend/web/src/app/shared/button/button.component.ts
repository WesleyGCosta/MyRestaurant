import { Component, input, output } from '@angular/core';
import { IconComponent } from '../icons/icon.component';

@Component({
  imports: [IconComponent],
  selector: 'app-button',
  styleUrl: './button.component.scss',
  templateUrl: './button.component.html',
})
export class ButtonComponent {
  text = input.required<string>();
  fullWidth = input<boolean>(false);
  loading = input<boolean>(false);
  textLoading = input<string>("Carregando...");
  icon = input<string>();
  disabled = input<boolean>(false);
  variant = input<'primary' | 'secondary'>('primary');

  clicked = output<Event>();


}
