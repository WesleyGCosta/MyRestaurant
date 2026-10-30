import { Component, input, output } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-button',
  styleUrl: './button.component.scss',
  templateUrl: './button.component.html',
})
export class ButtonComponent {
  text = input.required<string>();
  loading = input<boolean>(false);
  textLoading = input<string>("Carregando...");

  clicked = output<Event>();


}
