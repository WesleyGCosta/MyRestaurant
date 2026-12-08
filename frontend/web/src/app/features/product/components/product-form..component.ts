import { Component, effect, input, output, signal } from '@angular/core';
import { ProductModel, ProductRequest } from '../model/product.model';

import { ProductSchema } from '../model/product.schema';
import { form, FormField } from '@angular/forms/signals';
import { PRODUCT_CATEGORY_OPTIONS, PRODUCT_TYPE_OPTIONS, PRODUCT_UNIT_OPTIONS, ProductCategory, ProductType, ProductUnit } from '../model/product.label';
import { InputComponent } from '@app/shared/forms/input/input.component';
import { Select } from '@app/shared/forms/select/select';
import { Container } from '@app/shared/container/container';

const EMPTY_PRODUCT: ProductRequest = {
  name: '',
  category: null as unknown as ProductCategory,
  type: null as unknown as ProductType,
  unit: null as unknown as ProductUnit,
  price: 0,
  description: '',
};


@Component({
  imports: [Container, InputComponent, Select, FormField],
  selector: 'app-product-form',
  styleUrl: './product-form..component.scss',
  templateUrl: './product-form..component.html',
})
export class ProductFormComponent {

  readonly initialValue = input<ProductModel | null>(null);
  readonly submitLabel = input('Salvar');
  readonly loading = input(false);

  readonly submitted = output<ProductRequest>();
  readonly cancelled = output<void>();

  protected readonly model = signal<ProductRequest>({ ...EMPTY_PRODUCT });
  protected readonly productForm = form(this.model, ProductSchema);

  protected readonly categories = PRODUCT_CATEGORY_OPTIONS;
  protected readonly types = PRODUCT_TYPE_OPTIONS;
  protected readonly units = PRODUCT_UNIT_OPTIONS;

  constructor() {

    effect(() => {
      const value = this.initialValue();
      if (value) {
        const { id, ...request } = value;
        this.model.set(request);
      } else {
        this.model.set({ ...EMPTY_PRODUCT });
      }
    });
  }

  protected onSubmit(event: Event): void {
    event.preventDefault();

    if (this.productForm().invalid()) {
      this.productForm().markAsTouched();
      return;
    }

    this.submitted.emit(this.model());
  }


}
