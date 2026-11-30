data "aws_caller_identity" "current" {}

locals {
  # Debe coincidir con local.name de infra/envs/dev (prefijo de los recursos de dev).
  dev_name_prefix = "legado-dev"
}

# ---------------------------------------------------------------------------
# Bucket de estado
# ---------------------------------------------------------------------------

resource "aws_s3_bucket" "state" {
  #checkov:skip=CKV_AWS_18:Registro de acceso al bucket innecesario en dev; coste añadido sin beneficio
  #checkov:skip=CKV_AWS_144:Replicación entre regiones innecesaria por coste; el versionado cubre la recuperación
  #checkov:skip=CKV_AWS_145:Se usa SSE-S3 (AES256) por decisión de diseño; SSE-KMS añade coste
  #checkov:skip=CKV2_AWS_61:El ciclo de vida no aplica: el estado versionado debe conservarse
  #checkov:skip=CKV2_AWS_62:Notificaciones de eventos innecesarias para el bucket de estado
  bucket = var.state_bucket_name

  lifecycle {
    prevent_destroy = true
  }
}

resource "aws_s3_bucket_versioning" "state" {
  bucket = aws_s3_bucket.state.id

  versioning_configuration {
    status = "Enabled"
  }
}

resource "aws_s3_bucket_server_side_encryption_configuration" "state" {
  bucket = aws_s3_bucket.state.id

  rule {
    apply_server_side_encryption_by_default {
      sse_algorithm = "AES256"
    }
  }
}

resource "aws_s3_bucket_public_access_block" "state" {
  bucket = aws_s3_bucket.state.id

  block_public_acls       = true
  block_public_policy     = true
  ignore_public_acls      = true
  restrict_public_buckets = true
}

data "aws_iam_policy_document" "state_bucket" {
  statement {
    sid       = "DenyInsecureTransport"
    effect    = "Deny"
    actions   = ["s3:*"]
    resources = [aws_s3_bucket.state.arn, "${aws_s3_bucket.state.arn}/*"]

    principals {
      type        = "*"
      identifiers = ["*"]
    }

    condition {
      test     = "Bool"
      variable = "aws:SecureTransport"
      values   = ["false"]
    }
  }
}

resource "aws_s3_bucket_policy" "state" {
  bucket = aws_s3_bucket.state.id
  policy = data.aws_iam_policy_document.state_bucket.json

  depends_on = [aws_s3_bucket_public_access_block.state]
}

# ---------------------------------------------------------------------------
# OIDC de GitHub y rol de CI (solo plan)
# ---------------------------------------------------------------------------

resource "aws_iam_openid_connect_provider" "github" {
  url            = "https://token.actions.githubusercontent.com"
  client_id_list = ["sts.amazonaws.com"]
}

data "aws_iam_policy_document" "ci_plan_trust" {
  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRoleWithWebIdentity"]

    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }

    condition {
      test     = "StringEquals"
      variable = "token.actions.githubusercontent.com:aud"
      values   = ["sts.amazonaws.com"]
    }

    condition {
      test     = "StringLike"
      variable = "token.actions.githubusercontent.com:sub"
      values   = ["repo:${var.github_repository}:*"]
    }
  }
}

resource "aws_iam_role" "ci_plan" {
  name               = "legado-ci-plan"
  assume_role_policy = data.aws_iam_policy_document.ci_plan_trust.json
}

resource "aws_iam_role_policy_attachment" "ci_plan_readonly" {
  role       = aws_iam_role.ci_plan.name
  policy_arn = "arn:aws:iam::aws:policy/ReadOnlyAccess"
}

# Lectura del estado, escritura únicamente del archivo de bloqueo (.tflock) y
# lectura del secreto de claves de Nakama de dev.
data "aws_iam_policy_document" "ci_plan_state" {
  statement {
    sid       = "ReadState"
    effect    = "Allow"
    actions   = ["s3:GetObject"]
    resources = ["${aws_s3_bucket.state.arn}/envs/*"]
  }

  statement {
    sid       = "ListStateBucket"
    effect    = "Allow"
    actions   = ["s3:ListBucket"]
    resources = [aws_s3_bucket.state.arn]
  }

  statement {
    sid       = "WriteLockFile"
    effect    = "Allow"
    actions   = ["s3:PutObject", "s3:DeleteObject"]
    resources = ["${aws_s3_bucket.state.arn}/envs/*.tflock"]
  }

  # ReadOnlyAccess no incluye GetSecretValue, pero `plan` necesita leer la versión
  # del secreto de claves de Nakama para refrescarla. Solo ese secreto de dev
  # (Secrets Manager añade un sufijo aleatorio de 6 caracteres al ARN).
  statement {
    sid       = "ReadNakamaKeysSecret"
    effect    = "Allow"
    actions   = ["secretsmanager:GetSecretValue"]
    resources = ["arn:aws:secretsmanager:eu-west-1:${data.aws_caller_identity.current.account_id}:secret:${local.dev_name_prefix}-nakama-keys-*"]
  }
}

resource "aws_iam_role_policy" "ci_plan_state" {
  name   = "legado-ci-plan-state"
  role   = aws_iam_role.ci_plan.id
  policy = data.aws_iam_policy_document.ci_plan_state.json
}
