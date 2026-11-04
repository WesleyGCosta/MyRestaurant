
import { Component, computed, input, model } from '@angular/core';
import { FormValueControl, ValidationError } from '@angular/forms/signals';
import { IconComponent } from '@app/shared/icons/icon.component';


@Component({
  imports: [IconComponent],
  selector: 'app-input',
  styleUrl: './input.component.scss',
  templateUrl: './input.component.html',
})
export class InputComponent implements FormValueControl<string> {
  readonly value = model<any>();

  readonly touched = model<boolean>(false);
  readonly errors = input<readonly ValidationError.WithOptionalFieldTree[]>([]);
  readonly invalid = input<boolean>(false);
  readonly disabled = input<boolean>(false);
  readonly required = input<boolean>(false);

  readonly label = input.required<string>();
  readonly id = input.required<string>();
  readonly placeholder = input.required<string>();
  readonly type = input<'text' | 'email' | 'password' | "checkbox">('text');
  readonly icon = input<string>();

  protected showErrors() {
    return this.touched() && this.invalid();
  }

  isCheckbox = computed(() => this.type() === 'checkbox')

}