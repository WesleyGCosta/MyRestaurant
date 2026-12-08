import { Component, inject, signal } from '@angular/core';
import { PageHeader } from '@app/shared/page-header/page-header';
import { ButtonComponent } from '@app/shared/button/button.component';
import { ProductFormComponent } from '../../components/product-form..component';
import { finalize } from 'rxjs';
import { CreateProductRequest } from '../../model/product.model';
import { ProductService } from '../../service/product.service';
import { Router } from '@angular/router';

@Component({
  imports: [PageHeader, ButtonComponent, ProductFormComponent],
  selector: 'app-product.create',
  styleUrl: './product.create.scss',
  templateUrl: './product.create.html',
})
export class ProductCreate {
  private readonly service = inject(ProductService);
  private readonly router = inject(Router);

  protected readonly saving = signal(false);

  protected create(request: CreateProductRequest): void {
    this.saving.set(true);

    this.service
      .create(request)
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: () => this.back()
      });
  }

  protected back(): void {
    void this.router.navigate(['/restaurant/product']);
  }

}
