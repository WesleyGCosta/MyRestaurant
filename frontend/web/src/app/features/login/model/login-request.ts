import { email, required, schema } from "@angular/forms/signals"

export interface LoginRequest {
    email: string,
    password: string
    remember: boolean
}

export const LoginSchema = schema<LoginRequest>((p) => {
    required(p.email, { message: "Email é obrigatório" });
    email(p.email, { message: "Email inválido" });

    required(p.password, { message: "Senha é obrigatória" });
})