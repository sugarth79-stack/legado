terraform {
  required_version = ">= 1.11"

  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }
  }
}

# Raíz de un solo uso: se aplica a mano con estado LOCAL.
provider "aws" {
  region = "eu-west-1"

  default_tags {
    tags = {
      Project     = "legado"
      Environment = "bootstrap"
      ManagedBy   = "terraform"
    }
  }
}
