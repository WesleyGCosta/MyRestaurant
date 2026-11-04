import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-icon',
  styleUrl: './icon.component.scss',
  template: `
     <span
      class="icon"
      role="img"
      [attr.aria-label]="alt()"
      [style.width.px]="size()"
      [style.height.px]="size()"
      [style.background-color]="color()"
      [style.mask-image]="'url(' + src() + ')'"
      [style.webkit-mask-image]="'url(' + src() + ')'"
    ></span>
  `,
})
export class IconComponent {

  icon = input.required<string>();
  size = input<number>(16);
  alt = input<string>();
  color = input<string>("currentColor")

  src(): string {
    return `assets/icons/${this.icon()}.svg`;

  }
}
