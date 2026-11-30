variable "state_bucket_name" {
  description = "Nombre globalmente único del bucket S3 que guarda el estado de Terraform."
  type        = string
}

variable "github_repository" {
  description = "Repositorio de GitHub (propietario/nombre) autorizado a asumir el rol de CI de solo plan."
  type        = string
  default     = "sugarth79-stack/legado"
}
