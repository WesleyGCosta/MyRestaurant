import { ProductCategory, ProductType, ProductUnit } from "./product.label";


export interface ProductModel {
    id: string;
    name: string;
    category: ProductCategory;
    type: ProductType;
    price: number;
    description: string;
    unit: ProductUnit;
}

export type ProductRequest = Omit<ProductModel, 'id'>;

