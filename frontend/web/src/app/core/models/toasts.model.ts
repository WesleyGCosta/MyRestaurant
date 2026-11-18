export interface ToastsModel {
    id: string
    type: "success" | "info" | "warning" | "error";
    message: string
}