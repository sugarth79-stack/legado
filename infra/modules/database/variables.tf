variable "name" {
  description = "Prefijo para el nombre de los recursos de base de datos."
  type        = string
}

variable "vpc_id" {
  description = "ID de la VPC donde se crea el grupo de seguridad."
  type        = string
}

variable "subnet_ids" {
  description = "IDs de subredes (al menos dos, en AZ distintas) para el grupo de subredes de Aurora."
  type        = list(string)
}

variable "allowed_security_group_ids" {
  description = <<-EOT
    Grupos de seguridad con permiso de entrada al puerto 5432. Se indexan por
    posición en la lista (clave conocida en plan) para que los IDs puedan ser
    desconocidos hasta el apply sin romper for_each. Solo cuenta el número de
    elementos: debe conocerse en plan.
  EOT
  type        = list(string)
}

variable "engine_version" {
  description = "Versión de aurora-postgresql. El escalado a cero exige >= 16.3."
  type        = string
  default     = "16.8"

  validation {
    condition     = can(regex("^16\\.([3-9]|[1-9][0-9])", var.engine_version))
    error_message = "engine_version debe ser 16.3 o superior (16.x): el escalado a cero (0 ACU) de Aurora Serverless v2 no está disponible en versiones anteriores."
  }
}

variable "deletion_protection" {
  description = "Protección contra borrado del clúster (desactivada por defecto en dev)."
  type        = bool
  default     = false
}

variable "skip_final_snapshot" {
  description = "Omite la instantánea final al destruir el clúster (verdadero por defecto en dev)."
  type        = bool
  default     = true
}
