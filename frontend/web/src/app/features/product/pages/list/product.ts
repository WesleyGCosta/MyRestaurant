import { Component, inject, signal } from '@angular/core';
import { ButtonComponent } from '@app/shared/button/button.component';
import { PageHeader } from '@app/shared/page-header/page-header';
import { IconComponent } from '@app/shared/icons/icon.component';
import { Container } from '@app/shared/container/container';
import { ProductService } from '../../service/product.service';
import { ProductResponse } from '../../model/product.model';
import { rxResource } from '@angular/core/rxjs-interop';
import { PRODUCT_CATEGORY_LABEL, PRODUCT_TYPE_LABEL, PRODUCT_UNIT_LABEL } from '../../model/product.label';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';


@Component({
  imports: [ButtonComponent, PageHeader, IconComponent, Container, CurrencyPipe],
  selector: 'app-product',
  styleUrl: './product.scss',
  templateUrl: './product.html',
})
export class Product {
  protected cards = [
    { label: 'TOTAL DE PRODUTOS', value: 28, icon: 'restaurant', color: '#b45309' },
    { label: 'ITENS ATIVOS', value: 26, icon: 'restaurant', color: '#ea580c' },
    { label: 'PRODUÇÃO PRÓPRIA', value: 19, icon: 'restaurant', color: '#2563eb' },
    { label: 'REVENDA DIRETA', value: 9, icon: 'restaurant', color: '#4b5563' },
  ];

  protected readonly categoryLabel = PRODUCT_CATEGORY_LABEL;
  protected readonly typeLabel = PRODUCT_TYPE_LABEL;
  protected readonly unitLabel = PRODUCT_UNIT_LABEL;

  private readonly productService = inject(ProductService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly products = rxResource({
    stream: () => this.productService.getAll(),
    defaultValue: [],
  });

  create(){
    return this.router.navigate(['create'], {
        relativeTo: this.route
    });
  }



}
