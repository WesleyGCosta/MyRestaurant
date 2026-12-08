import { Component, computed, input, model } from '@angular/core';
import { FormValueControl, ValidationError } from '@angular/forms/signals';

export interface SelectOption {
  value: string;
  label: string;
}

@Component({
  imports: [],
  selector: 'app-select',
  styleUrl: './select.scss',
  templateUrl: './select.html',
})
export class Select implements FormValueControl<string> {
 readonly value = model('');
  readonly touched = model(false);
  readonly disabled = input(false);
  readonly errors = input<readonly ValidationError[]>([]);

  readonly id = input.required<string>();
  readonly label = input('');
  readonly placeholder = input('Selecione');
  readonly options = input<readonly SelectOption[]>([]);

  protected readonly showErrors = computed(() => this.touched() && this.errors().length > 0);

  protected onChange(event: Event): void {
    this.value.set((event.target as HTMLSelectElement).value);
  }

  
}
