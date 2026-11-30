# Nakama en ECS Fargate (ARM64) con imagen en ECR. Sin balanceador ni NAT.

data "aws_region" "current" {}

data "aws_iam_policy_document" "ecs_tasks_assume" {
  statement {
    actions = ["sts:AssumeRole"]

    principals {
      type        = "Service"
      identifiers = ["ecs-tasks.amazonaws.com"]
    }
  }
}

# --- Imagen ---

resource "aws_ecr_repository" "this" {
  #checkov:skip=CKV_AWS_51:En dev se reutiliza la etiqueta latest; las etiquetas inmutables obligarían a una etiqueta nueva por despliegue
  #checkov:skip=CKV_AWS_136:Cifrado AES256 por defecto; una CMK de KMS añade coste en dev
  name                 = "${var.name}-nakama"
  image_tag_mutability = "MUTABLE"
  force_delete         = true

  image_scanning_configuration {
    scan_on_push = true
  }
}

resource "aws_ecr_lifecycle_policy" "this" {
  repository = aws_ecr_repository.this.name

  policy = jsonencode({
    rules = [{
      rulePriority = 1
      description  = "Conserva solo las 5 imágenes más recientes"
      selection = {
        tagStatus   = "any"
        countType   = "imageCountMoreThan"
        countNumber = 5
      }
      action = { type = "expire" }
    }]
  })
}

# --- Logs ---

resource "aws_cloudwatch_log_group" "this" {
  #checkov:skip=CKV_AWS_158:Cifrado con la clave por defecto de CloudWatch; una CMK añade coste en dev
  #checkov:skip=CKV_AWS_338:Retención de 7 días en dev por coste; no se exige un año
  name              = "/ecs/${var.name}-nakama"
  retention_in_days = 7
}

# --- Clúster ---

resource "aws_ecs_cluster" "this" {
  #checkov:skip=CKV_AWS_65:Container Insights desactivado en dev por coste
  name = "${var.name}-nakama"

  setting {
    name  = "containerInsights"
    value = "disabled"
  }
}

# --- Roles IAM ---

# Ejecución: descarga la imagen de ECR, escribe logs y lee solo el secreto de la base de datos.
resource "aws_iam_role" "execution" {
  name               = "${var.name}-nakama-execution"
  assume_role_policy = data.aws_iam_policy_document.ecs_tasks_assume.json
}

resource "aws_iam_role_policy_attachment" "execution_managed" {
  role       = aws_iam_role.execution.name
  policy_arn = "arn:aws:iam::aws:policy/service-role/AmazonECSTaskExecutionRolePolicy"
}

data "aws_iam_policy_document" "execution_secret" {
  statement {
    actions   = ["secretsmanager:GetSecretValue"]
    resources = [var.db_secret_arn]
  }
}

resource "aws_iam_role_policy" "execution_secret" {
  name   = "read-db-secret"
  role   = aws_iam_role.execution.id
  policy = data.aws_iam_policy_document.execution_secret.json
}

# Tarea: sin permisos por ahora (Nakama no llama a la API de AWS).
resource "aws_iam_role" "task" {
  name               = "${var.name}-nakama-task"
  assume_role_policy = data.aws_iam_policy_document.ecs_tasks_assume.json
}

# --- Red ---

resource "aws_security_group" "nakama" {
  name        = "${var.name}-nakama"
  description = "Nakama: API y consola solo desde CIDR permitidos"
  vpc_id      = var.vpc_id

  tags = {
    Name = "${var.name}-nakama"
  }
}

resource "aws_vpc_security_group_ingress_rule" "api" {
  for_each = toset(var.allowed_cidrs)

  security_group_id = aws_security_group.nakama.id
  cidr_ipv4         = each.value
  ip_protocol       = "tcp"
  from_port         = 7350
  to_port           = 7350
  description       = "API de Nakama"
}

resource "aws_vpc_security_group_ingress_rule" "console" {
  for_each = toset(var.allowed_cidrs)

  security_group_id = aws_security_group.nakama.id
  cidr_ipv4         = each.value
  ip_protocol       = "tcp"
  from_port         = 7351
  to_port           = 7351
  description       = "Consola de Nakama"
}

# Salida abierta: sin NAT ni endpoints de VPC (cuestan dinero), la tarea llega a
# ECR, Secrets Manager y CloudWatch por el Internet Gateway con IP pública.
# También cubre la conexión a Aurora (5432) sin depender del SG de la base de datos.
resource "aws_vpc_security_group_egress_rule" "all" {
  #checkov:skip=CKV_AWS_382:Salida abierta necesaria para ECR, Secrets Manager y CloudWatch sin NAT ni endpoints de VPC (coste)
  security_group_id = aws_security_group.nakama.id
  cidr_ipv4         = "0.0.0.0/0"
  ip_protocol       = "-1"
  description       = "Salida a Internet y a Aurora"
}

# --- Tarea y servicio ---

resource "aws_ecs_task_definition" "this" {
  family                   = "${var.name}-nakama"
  requires_compatibilities = ["FARGATE"]
  network_mode             = "awsvpc"
  cpu                      = 512
  memory                   = 1024
  execution_role_arn       = aws_iam_role.execution.arn
  task_role_arn            = aws_iam_role.task.arn

  runtime_platform {
    operating_system_family = "LINUX"
    cpu_architecture        = "ARM64"
  }

  container_definitions = jsonencode([{
    name      = "nakama"
    image     = "${aws_ecr_repository.this.repository_url}:${var.image_tag}"
    essential = true

    # Con `sh -c` el comando debe ser UNA sola cadena (igual que local/docker-compose.yml).
    entryPoint = ["/bin/sh", "-ecx"]
    command = [join(" ", [
      "/nakama/nakama migrate up --database.address \"$DB_USER:$DB_PASS@$DB_HOST:5432/$DB_NAME\" &&",
      "exec /nakama/nakama --name nakama1",
      "--database.address \"$DB_USER:$DB_PASS@$DB_HOST:5432/$DB_NAME\"",
      "--runtime.js_entrypoint index.js",
    ])]

    portMappings = [
      { containerPort = 7350, protocol = "tcp" },
      { containerPort = 7351, protocol = "tcp" },
    ]

    # Nada sensible aquí: la contraseña va solo en `secrets`.
    environment = [
      { name = "DB_HOST", value = var.db_endpoint },
      { name = "DB_NAME", value = var.db_name },
    ]

    secrets = [
      { name = "DB_USER", valueFrom = "${var.db_secret_arn}:username::" },
      { name = "DB_PASS", valueFrom = "${var.db_secret_arn}:password::" },
    ]

    logConfiguration = {
      logDriver = "awslogs"
      options = {
        "awslogs-group"         = aws_cloudwatch_log_group.this.name
        "awslogs-region"        = data.aws_region.current.region
        "awslogs-stream-prefix" = "nakama"
      }
    }
  }])
}

resource "aws_ecs_service" "this" {
  #checkov:skip=CKV_AWS_333:IP pública necesaria: sin NAT ni endpoints de VPC (coste) la tarea no llegaría a ECR ni Secrets Manager; acceso limitado por SG a allowed_cidrs
  name             = "${var.name}-nakama"
  cluster          = aws_ecs_cluster.this.id
  task_definition  = aws_ecs_task_definition.this.arn
  desired_count    = var.desired_count
  launch_type      = "FARGATE"
  platform_version = "LATEST"

  # Una sola tarea en dev: se sustituye sin arrancar una segunda (ahorra coste).
  deployment_minimum_healthy_percent = 0
  deployment_maximum_percent         = 100

  network_configuration {
    subnets          = var.subnet_ids
    security_groups  = [aws_security_group.nakama.id]
    assign_public_ip = true
  }

  # El script de arranque/parada cambia desired_count fuera de Terraform.
  lifecycle {
    ignore_changes = [desired_count]
  }
}
