# Entorno dev: red -> base de datos y Nakama -> presupuesto.

provider "aws" {
  region = "eu-west-1"

  default_tags {
    tags = {
      Project     = "legado"
      Environment = "dev"
      ManagedBy   = "terraform"
    }
  }
}

locals {
  name = "legado-dev"
}

module "network" {
  source = "../../modules/network"

  name = local.name
}

# No hay ciclo: el SG de Nakama no depende de la base de datos y el clúster
# Aurora solo depende del ID de ese SG (la lista tiene longitud 1, conocida en plan).
module "database" {
  source = "../../modules/database"

  name                       = local.name
  vpc_id                     = module.network.vpc_id
  subnet_ids                 = module.network.public_subnet_ids
  allowed_security_group_ids = [module.nakama.security_group_id]
}

module "nakama" {
  source = "../../modules/nakama"

  name          = local.name
  vpc_id        = module.network.vpc_id
  subnet_ids    = module.network.public_subnet_ids
  allowed_cidrs = var.allowed_cidrs
  db_endpoint   = module.database.cluster_endpoint
  db_secret_arn = module.database.master_user_secret_arn
  db_name       = module.database.database_name
  image_tag     = var.nakama_image_tag
}

module "budget" {
  source = "../../modules/budget"

  name  = "${local.name}-mensual"
  email = var.budget_email
}
