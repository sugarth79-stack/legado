output "ecr_repository_url" {
  description = "URL del repositorio ECR de la imagen de Nakama."
  value       = module.nakama.ecr_repository_url
}

output "cluster_name" {
  description = "Nombre del clúster ECS."
  value       = module.nakama.cluster_name
}

output "service_name" {
  description = "Nombre del servicio ECS de Nakama."
  value       = module.nakama.service_name
}

output "db_endpoint" {
  description = "Endpoint de escritura de Aurora."
  value       = module.database.cluster_endpoint
}
