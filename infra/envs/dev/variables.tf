variable "allowed_cidrs" {
  description = "CIDR con acceso a la API (7350) y la consola (7351) de Nakama."
  type        = list(string)

  validation {
    condition = (
      length(var.allowed_cidrs) > 0 &&
      alltrue([for c in var.allowed_cidrs : can(cidrnetmask(c)) && c != "0.0.0.0/0"])
    )
    error_message = "allowed_cidrs debe tener al menos un CIDR IPv4 válido (p. ej. \"203.0.113.10/32\") y ninguno puede ser \"0.0.0.0/0\": la API y la consola de Nakama no se abren a todo Internet."
  }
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
