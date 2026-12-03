import { ProductCategory, ProductType, ProductUnit } from "./product.label";


export interface ProductResponse {
    id: string;
    name: string;
    category: ProductCategory;
    type: ProductType;
    price: number;
    description: string;
    unit: ProductUnit;
}

export type CreateProductRequest = Omit<ProductResponse, 'id'>;
export type UpdateProductRequest = Partial<CreateProductRequest>;

