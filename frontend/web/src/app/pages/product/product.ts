import { Component } from '@angular/core';
import { ButtonComponent } from '@app/shared/button/button.component';
import { PageHeader } from '@app/shared/page-header/page-header';
import { IconComponent } from '@app/shared/icons/icon.component';
import { Container } from '@app/shared/container/container';


@Component({
  imports: [ButtonComponent, PageHeader, IconComponent, Container],
  selector: 'app-product',
  styleUrl: './product.scss',
  templateUrl: './product.html',
})
export class Product {

  cards = [
    { label: 'TOTAL DE PRODUTOS', value: 28, icon: 'restaurant', color: '#b45309' },
    { label: 'ITENS ATIVOS', value: 26, icon: 'restaurant', color: '#ea580c' },
    { label: 'PRODUÇÃO PRÓPRIA', value: 19, icon: 'restaurant', color: '#2563eb' },
    { label: 'REVENDA DIRETA', value: 9, icon: 'restaurant', color: '#4b5563' },
  ];


}
