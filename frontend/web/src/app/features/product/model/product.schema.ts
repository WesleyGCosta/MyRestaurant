import { maxLength, min, minLength, required, schema } from '@angular/forms/signals';
import { CreateProductRequest } from './product.model';

export const ProductSchema = schema<CreateProductRequest>((p) => {
  required(p.name, { message: 'Nome é obrigatório' });
  minLength(p.name, 2, { message: 'Nome muito curto' });

  required(p.description, { message: "Descrição é obrigatória" })
  maxLength(p.description, 500, { message: "Máximo de 500 caracteres permitidos " })

  required(p.category, { message: 'Categoria é obrigatória' });
  required(p.type, { message: 'Tipo é obrigatório' });
  required(p.unit, { message: 'Unidade é obrigatória' });

  min(p.price, 0.01, { message: 'Preço deve ser maior que zero' });
});