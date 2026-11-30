output "ecr_repository_url" {
  description = "URL del repositorio ECR de la imagen de Nakama."
  value       = aws_ecr_repository.this.repository_url
}

output "cluster_name" {
  description = "Nombre del clúster ECS."
  value       = aws_ecs_cluster.this.name
}

output "service_name" {
  description = "Nombre del servicio ECS de Nakama."
  value       = aws_ecs_service.this.name
}

output "security_group_id" {
  description = "ID del grupo de seguridad de Nakama (para permitirlo en la base de datos)."
  value       = aws_security_group.nakama.id
}

output "log_group_name" {
  description = "Nombre del grupo de logs de CloudWatch."
  value       = aws_cloudwatch_log_group.this.name
}

output "nakama_keys_secret_arn" {
  description = "ARN del secreto de Secrets Manager con las claves de Nakama (solo el ARN, nunca los valores)."
  value       = aws_secretsmanager_secret.keys.arn
}
