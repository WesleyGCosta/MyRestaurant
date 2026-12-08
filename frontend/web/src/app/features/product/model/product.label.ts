export type ProductCategory =
  | 'Beverage' | 'Lunchbox' | 'Snack' | 'Dessert' | 'SideDish' | 'Other';

export type ProductType = 'Food' | 'Drink';

export type ProductUnit = 'Unit' | 'Kilogram' | 'Liter';

export const PRODUCT_CATEGORY_LABEL: Record<ProductCategory, string> = {
  Beverage: 'Bebida',
  Lunchbox: 'Marmita',
  Snack: 'Lanche',
  Dessert: 'Sobremesa',
  SideDish: 'Acompanhamento',
  Other: 'Outro',
};

export const PRODUCT_TYPE_LABEL: Record<ProductType, string> = {
  Food: 'Comida',
  Drink: 'Bebida',
};

export const PRODUCT_UNIT_LABEL: Record<ProductUnit, string> = {
  Unit: 'Unidade',
  Kilogram: 'Quilograma',
  Liter: 'Litro',
};


export interface Option<T extends string> {
  value: T;
  label: string;
}

export function toOptions<T extends string>(labels: Record<T, string>): Option<T>[] {
  return (Object.entries(labels) as [T, string][]).map(([value, label]) => ({ value, label }));
}

export const PRODUCT_CATEGORY_OPTIONS = toOptions(PRODUCT_CATEGORY_LABEL);
export const PRODUCT_TYPE_OPTIONS = toOptions(PRODUCT_TYPE_LABEL);
export const PRODUCT_UNIT_OPTIONS = toOptions(PRODUCT_UNIT_LABEL);