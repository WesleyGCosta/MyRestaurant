import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../icons/icon.component';

interface BreadcrumbItem {
  label: string;
  route?: string;
  icon?:string;
}

@Component({
  imports: [RouterLink, IconComponent],
  selector: 'app-page-header',
  styleUrl: './page-header.scss',
  templateUrl: './page-header.html',
})
export class PageHeader {
  breadcrumb = input.required<BreadcrumbItem[]>();
  title = input.required<string>()
  description = input.required<string>();
}
