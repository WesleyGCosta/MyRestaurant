import { Component, computed, inject, input, signal } from '@angular/core';
import { PageHeader } from '@app/shared/page-header/page-header';
import { ButtonComponent } from '@app/shared/button/button.component';
import { ProductFormComponent } from '../../components/product-form..component';
import { ProductRequest} from '../../model/product.model';
import { ProductService } from '../../service/product.service';
import { rxResource } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  imports: [PageHeader, ButtonComponent, ProductFormComponent],
  selector: 'app-product.edit',
  styleUrl: './product.edit.scss',
  templateUrl: './product.edit.html',
})
export class ProductEdit {
  private readonly productService = inject(ProductService);
  private readonly router = inject(Router);

  readonly id = input.required<string>();
  protected readonly saving = signal(false);

  protected readonly product = rxResource({
    params: () => this.id(),
    stream: ({ params: id }) => this.productService.getById(id)
  });

  protected readonly notFound = computed(() => {
    const err = this.product.error();
    return err instanceof HttpErrorResponse && err.status === 404;
  });

  protected cancel() {
    void this.router.navigate(['restaurant/product']);
  }

  protected save(request: ProductRequest) {
    this.saving.set(true);
    this.productService.update(this.id(), request).subscribe({
      next: () => this.router.navigate(['restaurant/product']),
      error: () => this.saving.set(false),
    });
  }
}
