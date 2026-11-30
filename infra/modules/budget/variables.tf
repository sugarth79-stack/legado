variable "name" {
  description = "Nombre del presupuesto."
  type        = string
}

variable "limit_usd" {
  description = "Límite mensual en dólares."
  type        = number
  default     = 10
}

variable "email" {
  description = "Correo que recibe los avisos del presupuesto."
  type        = string
}
