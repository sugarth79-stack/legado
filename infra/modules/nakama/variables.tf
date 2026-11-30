variable "name" {
  description = "Prefijo para el nombre de los recursos de Nakama."
  type        = string
}

variable "vpc_id" {
  description = "ID de la VPC donde se crea el grupo de seguridad."
  type        = string
}

variable "subnet_ids" {
  description = "IDs de subredes públicas donde se ejecuta la tarea Fargate (con IP pública)."
  type        = list(string)
}

variable "allowed_cidrs" {
  description = "CIDR con permiso de entrada a los puertos 7350 (API) y 7351 (consola)."
  type        = list(string)

  validation {
    condition = (
      length(var.allowed_cidrs) > 0 &&
      alltrue([for c in var.allowed_cidrs : can(cidrnetmask(c)) && c != "0.0.0.0/0"])
    )
    error_message = "allowed_cidrs debe tener al menos un CIDR IPv4 válido (p. ej. \"203.0.113.10/32\") y ninguno puede ser \"0.0.0.0/0\": la API y la consola de Nakama no se abren a todo Internet."
  }
}

variable "db_endpoint" {
  description = "Endpoint de escritura de Aurora (DB_HOST)."
  type        = string
}

variable "db_secret_arn" {
  description = "ARN del secreto de Secrets Manager con usuario y contraseña de la base de datos."
  type        = string
}

variable "db_name" {
  description = "Nombre de la base de datos de Nakama (DB_NAME)."
  type        = string
}

variable "image_tag" {
  description = "Etiqueta de la imagen en ECR."
  type        = string
  default     = "latest"
}

variable "desired_count" {
  description = "Número inicial de tareas. Por defecto 0 (apagado); el script de arranque lo cambia fuera de Terraform."
  type        = number
  default     = 0
}
