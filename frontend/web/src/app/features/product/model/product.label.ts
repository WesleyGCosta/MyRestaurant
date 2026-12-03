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