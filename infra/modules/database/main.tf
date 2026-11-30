# Aurora PostgreSQL Serverless v2 con escalado a cero (0 a 2 ACU).

locals {
  database_name = "nakama"
  port          = 5432

  # Clave por índice: los IDs de SG pueden ser desconocidos en plan (p. ej. el
  # SG de Nakama creado en el mismo apply), pero la longitud de la lista no.
  allowed_security_groups = { for i, id in var.allowed_security_group_ids : tostring(i) => id }
}

resource "aws_db_subnet_group" "this" {
  name       = "${var.name}-db"
  subnet_ids = var.subnet_ids

  tags = {
    Name = "${var.name}-db"
  }
}

resource "aws_security_group" "database" {
  name        = "${var.name}-db"
  description = "Acceso a Aurora PostgreSQL solo desde los SG permitidos"
  vpc_id      = var.vpc_id

  tags = {
    Name = "${var.name}-db"
  }
}

# Una regla por SG permitido; así otros módulos pasan su SG sin dependencia circular.
# No se define egreso: RDS no inicia conexiones salientes.
resource "aws_vpc_security_group_ingress_rule" "from_allowed" {
  for_each = local.allowed_security_groups

  security_group_id            = aws_security_group.database.id
  referenced_security_group_id = each.value
  ip_protocol                  = "tcp"
  from_port                    = local.port
  to_port                      = local.port
  description                  = "PostgreSQL desde SG permitido ${each.key}"
}

resource "aws_rds_cluster" "this" {
  #checkov:skip=CKV_AWS_162:Autenticación IAM no usada; Nakama usa la contraseña gestionada en Secrets Manager
  #checkov:skip=CKV_AWS_139:Protección contra borrado parametrizable; desactivada por defecto en dev
  #checkov:skip=CKV_AWS_324:Exportación de logs a CloudWatch desactivada en dev por coste
  #checkov:skip=CKV_AWS_325:Exportación de logs a CloudWatch desactivada en dev por coste
  #checkov:skip=CKV_AWS_327:Se usa la clave KMS por defecto de RDS; una CMK añade coste
  #checkov:skip=CKV2_AWS_27:Registro de consultas (log_statement) no configurado en dev; exige grupo de parámetros y exportación de logs con coste
  #checkov:skip=CKV2_AWS_8:Copias de seguridad mínimas (1 día) en dev; sin plan de AWS Backup
  cluster_identifier = "${var.name}-aurora"
  engine             = "aurora-postgresql"
  engine_mode        = "provisioned"
  engine_version     = var.engine_version

  database_name               = local.database_name
  master_username             = "nakama"
  manage_master_user_password = true

  db_subnet_group_name   = aws_db_subnet_group.this.name
  vpc_security_group_ids = [aws_security_group.database.id]
  port                   = local.port

  storage_encrypted       = true
  copy_tags_to_snapshot   = true
  backup_retention_period = 1

  deletion_protection = var.deletion_protection
  skip_final_snapshot = var.skip_final_snapshot

  serverlessv2_scaling_configuration {
    min_capacity             = 0
    max_capacity             = 2
    seconds_until_auto_pause = 300
  }

  # AWS aplica las actualizaciones menores automáticas: sin esto, el siguiente
  # plan intentaría volver a la versión fijada (un downgrade que fallaría).
  lifecycle {
    ignore_changes = [engine_version]
  }
}

resource "aws_rds_cluster_instance" "this" {
  #checkov:skip=CKV_AWS_118:Monitorización mejorada desactivada en dev por coste
  #checkov:skip=CKV_AWS_353:Performance Insights desactivado en dev por coste
  #checkov:skip=CKV_AWS_354:Performance Insights sin CMK; desactivado en dev por coste
  cluster_identifier   = aws_rds_cluster.this.id
  identifier           = "${var.name}-aurora-1"
  instance_class       = "db.serverless"
  engine               = aws_rds_cluster.this.engine
  engine_version       = aws_rds_cluster.this.engine_version
  publicly_accessible  = false
  db_subnet_group_name = aws_db_subnet_group.this.name

  auto_minor_version_upgrade = true
  copy_tags_to_snapshot      = true

  # AWS aplica las actualizaciones menores automáticas: sin esto, el siguiente
  # plan intentaría volver a la versión fijada (un downgrade que fallaría).
  lifecycle {
    ignore_changes = [engine_version]
  }
}
