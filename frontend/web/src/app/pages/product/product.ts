import { Component } from '@angular/core';
import { ButtonComponent } from '@app/shared/button/button.component';
import { PageHeader } from '@app/shared/page-header/page-header';
import { Card } from '@app/shared/card/card';
import { IconComponent } from '@app/shared/icons/icon.component';


@Component({
  imports: [ButtonComponent, PageHeader, Card, IconComponent],
  selector: 'app-product',
  styleUrl: './product.scss',
  templateUrl: './product.html',
})
export class Product { }
