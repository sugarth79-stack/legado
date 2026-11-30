variable "name" {
  description = "Prefijo para el nombre de los recursos de red."
  type        = string
}

variable "cidr_block" {
  description = "CIDR de la VPC."
  type        = string
  default     = "10.40.0.0/16"
}
