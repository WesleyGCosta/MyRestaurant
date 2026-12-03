import { HttpClient } from "@angular/common/http";
import { inject, Service } from "@angular/core";
import { environment } from "../../../../environments/environment";
import { CreateProductRequest, ProductResponse, UpdateProductRequest } from "../model/product.model";



@Service()
export class ProductService {
    http = inject(HttpClient);
    productUrl = `${environment.apiUrl}/products`;

    getAll() {
        return this.http.get<ProductResponse[]>(this.productUrl);
    }

    getById(id: string) {
        return this.http.get<ProductResponse>(`${this.productUrl}/${id}`);
    }

    create(request: CreateProductRequest) {
        return this.http.post<ProductResponse>(this.productUrl, request);
    }

    update(id: string, request: UpdateProductRequest) {
        return this.http.patch<ProductResponse>(`${this.productUrl}/${id}`, request);
    }

    delete(id: string) {
        return this.http.delete<void>(`${this.productUrl}/${id}`);
    }

}