import { HttpClient } from "@angular/common/http";
import { inject, Service } from "@angular/core";
import { environment } from "../../../../environments/environment";
import { ProductModel, ProductRequest } from "../model/product.model";



@Service()
export class ProductService {
    http = inject(HttpClient);
    productUrl = `${environment.apiUrl}/products`;

    getAll() {
        return this.http.get<ProductModel[]>(this.productUrl);
    }

    getById(id: string) {
        return this.http.get<ProductModel>(`${this.productUrl}/${id}`);
    }

    create(request: ProductRequest) {
        return this.http.post<ProductModel>(this.productUrl, request);
    }

    update(id: string, request: ProductRequest) {
        return this.http.put<ProductModel>(`${this.productUrl}/${id}`, request);
    }

    delete(id: string) {
        return this.http.delete<void>(`${this.productUrl}/${id}`);
    }

}