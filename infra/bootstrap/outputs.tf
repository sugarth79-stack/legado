output "state_bucket_name" {
  description = "Nombre del bucket S3 de estado, para el bloque backend de cada entorno."
  value       = aws_s3_bucket.state.id
}

output "ci_plan_role_arn" {
  description = "ARN del rol OIDC que usa GitHub Actions para ejecutar solo terraform plan."
  value       = aws_iam_role.ci_plan.arn
}
