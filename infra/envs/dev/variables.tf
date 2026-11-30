variable "allowed_cidrs" {
  description = "CIDR con acceso a la API (7350) y la consola (7351) de Nakama."
  type        = list(string)
}

variable "budget_email" {
  description = "Correo que recibe los avisos del presupuesto mensual."
  type        = string
}

variable "nakama_image_tag" {
  description = "Etiqueta de la imagen de Nakama en ECR."
  type        = string
  default     = "latest"
}
