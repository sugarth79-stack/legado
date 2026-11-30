#!/usr/bin/env bash
# Arranca, para o consulta el servicio de Nakama en AWS (entorno dev).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
TF_BIN="${TF_BIN:-terraform}"
REGION="${AWS_REGION:-eu-west-1}"
ENV_DIR="$ROOT/infra/envs/dev"

usage() {
  cat <<USAGE
Uso: $(basename "$0") up|down|status

  up      Arranca Nakama (desired-count 1)
  down    Para Nakama (desired-count 0)
  status  Muestra el estado del servicio y la IP pública de la tarea

Variables: TF_BIN (por defecto terraform), AWS_REGION (por defecto eu-west-1)
USAGE
}

tf_output() {
  "$TF_BIN" -chdir="$ENV_DIR" output -raw "$1"
}

set_count() {
  aws ecs update-service --region "$REGION" --cluster "$CLUSTER" \
    --service "$SERVICE" --desired-count "$1" \
    --query 'service.{servicio:serviceName,deseadas:desiredCount}' --output table
}

show_status() {
  aws ecs describe-services --region "$REGION" --cluster "$CLUSTER" \
    --services "$SERVICE" \
    --query 'services[0].{estado:status,deseadas:desiredCount,en_marcha:runningCount,pendientes:pendingCount}' \
    --output table

  local task_arn eni_id ip
  task_arn="$(aws ecs list-tasks --region "$REGION" --cluster "$CLUSTER" \
    --service-name "$SERVICE" --desired-status RUNNING \
    --query 'taskArns[0]' --output text)"
  if [[ -z "$task_arn" || "$task_arn" == "None" ]]; then
    echo "No hay ninguna tarea en marcha."
    return 0
  fi

  eni_id="$(aws ecs describe-tasks --region "$REGION" --cluster "$CLUSTER" \
    --tasks "$task_arn" \
    --query "tasks[0].attachments[0].details[?name=='networkInterfaceId'].value | [0]" \
    --output text)"
  if [[ -z "$eni_id" || "$eni_id" == "None" ]]; then
    echo "La tarea aún no tiene interfaz de red."
    return 0
  fi

  ip="$(aws ec2 describe-network-interfaces --region "$REGION" \
    --network-interface-ids "$eni_id" \
    --query 'NetworkInterfaces[0].Association.PublicIp' --output text)"
  if [[ -z "$ip" || "$ip" == "None" ]]; then
    echo "La tarea aún no tiene IP pública."
  else
    echo "IP pública: $ip (API 7350, consola 7351)"
  fi
}

if [[ $# -ne 1 ]]; then
  usage >&2
  exit 1
fi

case "$1" in
  up | down | status) ;;
  -h | --help)
    usage
    exit 0
    ;;
  *)
    echo "Argumento no válido: $1" >&2
    usage >&2
    exit 1
    ;;
esac

CLUSTER="$(tf_output cluster_name)"
SERVICE="$(tf_output service_name)"

case "$1" in
  up) set_count 1 ;;
  down) set_count 0 ;;
  status) show_status ;;
esac
