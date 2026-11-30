output "cluster_endpoint" {
  description = "Endpoint de escritura del clúster Aurora."
  value       = aws_rds_cluster.this.endpoint
}

output "port" {
  description = "Puerto de PostgreSQL."
  value       = aws_rds_cluster.this.port
}

output "master_user_secret_arn" {
  description = "ARN del secreto de Secrets Manager con la contraseña del usuario maestro."
  value       = aws_rds_cluster.this.master_user_secret[0].secret_arn
}

output "security_group_id" {
  description = "ID del grupo de seguridad de la base de datos."
  value       = aws_security_group.database.id
}

output "database_name" {
  description = "Nombre de la base de datos inicial."
  value       = local.database_name
}
