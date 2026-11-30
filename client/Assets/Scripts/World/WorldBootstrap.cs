using Legado.Client.Combat;
using Legado.Client.Player;
using Legado.Client.Provisional;
using Legado.Client.UI;
using UnityEngine;

namespace Legado.Client.World
{
    /// <summary>
    /// Monta el mundo de prueba en tiempo de ejecución (la escena solo contiene este componente):
    /// luz direccional, suelo, personaje con CharacterController, cámara en tercera persona,
    /// selección de objetivo, un muñeco de prácticas a 10 m delante del personaje, el combate de
    /// prueba y el HUD (con un único LocalizationHub compartido, en español por defecto).
    /// Los modelos de Kenney (importados con glTFast) los asigna ProjectSetup; si falta alguno
    /// se usan primitivas de Unity.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldBootstrap : MonoBehaviour
    {
        // Tamaño (m) del lado del suelo cuadrado; cubre los 40 m de alcance de Tab. Valor técnico.
        private const float GroundSizeMeters = 100f;

        // Máximo de piezas por lado al embaldosar el suelo con el modelo de Kenney. Valor técnico.
        private const int MaxTilesPerSide = 60;

        // Tamaño mínimo (m) que debe tener una pieza de suelo para usarla. Valor técnico.
        private const float MinTileSizeMeters = 0.5f;

        // Altura (m) del personaje si se usa la cápsula sustituta.
        private const float FallbackCharacterHeight = 2f;

        // Posiciones fijas de la decoración (m, plano XZ). Distribución técnica, no diseño de nivel.
        private static readonly Vector2[] DecorationSpots =
        {
            new Vector2(-6f, 4f), new Vector2(5f, -3f), new Vector2(8f, 12f), new Vector2(-10f, 15f),
            new Vector2(3f, 20f), new Vector2(-4f, -8f), new Vector2(12f, 2f), new Vector2(-14f, -2f),
        };

        [Tooltip("Modelo del personaje (character.glb). Si es null se usa una cápsula.")]
        public GameObject characterPrefab;

        [Tooltip("Pieza de suelo que se embaldosa (platform-large.glb). Si es null se usa un cubo plano.")]
        public GameObject groundPrefab;

        [Tooltip("Piezas de decoración sin colisión (hierba, bandera...). Opcional.")]
        public GameObject[] decorationPrefabs = new GameObject[0];

        [Tooltip("Giro (grados) que se aplica al modelo del personaje si no mira hacia +Z.")]
        public float characterModelYawOffset;

        private bool built;

        private void Awake()
        {
            if (built)
                return;
            built = true;

            CreateLight();
            CreateGround();
            CreateDecoration();
            var player = CreatePlayer(out var playerHeight);
            CreateTrainingDummy(player.transform);
            var camera = CreateCamera(player, playerHeight, out var targeting);
            var combat = CreateCombat(player, targeting);
            HudBuilder.Build(LocalizationHub.CreateDefault(), combat, targeting, camera);

            // Con autoSyncTransforms desactivado, sincroniza ya las posiciones fijadas por transform
            // para que el CharacterController parta de su sitio.
            Physics.SyncTransforms();
        }

        private static void CreateLight()
        {
            var go = new GameObject("Directional Light");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private void CreateGround()
        {
            // La colisión del suelo siempre es un cubo: las piezas glb no traen colisionadores.
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(GroundSizeMeters, 1f, GroundSizeMeters);
            ground.transform.position = new Vector3(0f, -0.5f, 0f);

            if (TryTileGround())
                ground.GetComponent<MeshRenderer>().enabled = false;
        }

        // Embaldosa el suelo con la pieza de Kenney de forma que su cara superior quede en y = 0.
        private bool TryTileGround()
        {
            if (groundPrefab == null)
                return false;

            // Se mide una pieza de prueba en el origen; los límites quedan relativos a su pivote.
            var probe = Instantiate(groundPrefab, Vector3.zero, Quaternion.identity);
            var bounds = CombinedBounds(probe);
            Discard(probe);
            if (bounds.size.x < MinTileSizeMeters || bounds.size.z < MinTileSizeMeters)
                return false;

            var perSideX = Mathf.Min(MaxTilesPerSide, Mathf.CeilToInt(GroundSizeMeters / bounds.size.x));
            var perSideZ = Mathf.Min(MaxTilesPerSide, Mathf.CeilToInt(GroundSizeMeters / bounds.size.z));
            var tiles = new GameObject("GroundTiles").transform;
            var startX = -(perSideX - 1) * bounds.size.x * 0.5f;
            var startZ = -(perSideZ - 1) * bounds.size.z * 0.5f;
            for (var ix = 0; ix < perSideX; ix++)
            {
                for (var iz = 0; iz < perSideZ; iz++)
                {
                    var center = new Vector3(startX + ix * bounds.size.x, 0f, startZ + iz * bounds.size.z);
                    // Desplaza la pieza para que el centro de sus límites caiga en la celda y su techo en y = 0.
                    var position = center - new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
                    Instantiate(groundPrefab, position, Quaternion.identity, tiles);
                }
            }
            return true;
        }

        private void CreateDecoration()
        {
            if (decorationPrefabs == null || decorationPrefabs.Length == 0)
                return;

            var root = new GameObject("Decoration").transform;
            var placed = 0;
            for (var i = 0; i < DecorationSpots.Length; i++)
            {
                var prefab = decorationPrefabs[i % decorationPrefabs.Length];
                if (prefab == null)
                    continue;
                var spot = DecorationSpots[i];
                var instance = Instantiate(prefab, Vector3.zero, Quaternion.identity, root);
                var bounds = CombinedBounds(instance);
                // Apoya la pieza en el suelo (base en y = 0); los límites se midieron con el pivote en el origen.
                instance.transform.position = new Vector3(spot.x, -bounds.min.y, spot.y);
                placed++;
            }
            if (placed == 0)
                Destroy(root.gameObject);
        }

        private PlayerController CreatePlayer(out float height)
        {
            var root = new GameObject("Player");
            root.transform.position = Vector3.zero;
            root.transform.rotation = Quaternion.identity;

            var controller = root.AddComponent<CharacterController>();
            var modelAnimation = AttachCharacterModel(root.transform, out height);
            controller.height = height;
            controller.radius = Mathf.Min(0.4f, height * 0.25f);
            controller.center = new Vector3(0f, height * 0.5f, 0f);
            // El suelo tiene la cara superior en y = 0: se coloca el personaje justo encima.
            root.transform.position = new Vector3(0f, controller.skinWidth, 0f);

            var input = root.AddComponent<PlayerInputReader>();
            var player = root.AddComponent<PlayerController>();
            player.Initialize(input, modelAnimation);
            return player;
        }

        // Instancia el modelo (o una cápsula) como hijo, con los pies en el origen del personaje.
        private Animation AttachCharacterModel(Transform root, out float height)
        {
            if (characterPrefab != null)
            {
                var model = Instantiate(characterPrefab, root);
                model.name = "Model";
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.Euler(0f, characterModelYawOffset, 0f);
                var bounds = CombinedBounds(model);
                if (bounds.size.y > 0.1f)
                {
                    height = bounds.size.y;
                    model.transform.localPosition = new Vector3(0f, -bounds.min.y, 0f);
                    // glTFast crea el componente Animation (legacy) en la raíz del modelo importado.
                    return model.GetComponentInChildren<Animation>();
                }
                Discard(model);
            }

            height = FallbackCharacterHeight;
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "Model";
            RemoveCollider(capsule);
            capsule.transform.SetParent(root, false);
            capsule.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            return null;
        }

        private static void CreateTrainingDummy(Transform player)
        {
            var dummy = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            dummy.name = "TrainingDummy";
            // El cilindro primitivo mide 2 m de alto con el centro en su origen.
            var position = player.position + player.forward * ProvisionalValues.DummyDistanceMeters;
            dummy.transform.position = new Vector3(position.x, 1f, position.z);
            dummy.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            // Mira hacia el personaje.
            dummy.transform.rotation = Quaternion.LookRotation(-player.forward, Vector3.up);

            dummy.AddComponent<Targetable>().Initialize(ProvisionalValues.DummyId, ProvisionalValues.DummyNameKey);
            dummy.AddComponent<TrainingDummy>();
        }

        private static Camera CreateCamera(PlayerController player, float playerHeight, out TargetingController targeting)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var camera = go.AddComponent<Camera>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 500f;

            var input = player.GetComponent<PlayerInputReader>();
            var thirdPerson = go.AddComponent<ThirdPersonCamera>();
            thirdPerson.Initialize(player.transform, player, input, playerHeight * 0.9f);

            targeting = player.gameObject.AddComponent<TargetingController>();
            targeting.Initialize(player.transform, input, camera);
            return camera;
        }

        private static PlayerCombat CreateCombat(PlayerController player, TargetingController targeting)
        {
            var combat = player.gameObject.AddComponent<PlayerCombat>();
            combat.Initialize(player, player.GetComponent<PlayerInputReader>(), targeting);
            return combat;
        }

        private static void RemoveCollider(GameObject go)
        {
            var collider = go.GetComponent<Collider>();
            if (collider == null)
                return;
            // Se desactiva ya y se destruye al final del fotograma para que no choque con el CharacterController.
            collider.enabled = false;
            Destroy(collider);
        }

        // Oculta ya un objeto auxiliar y lo destruye al final del fotograma.
        private static void Discard(GameObject go)
        {
            go.SetActive(false);
            Destroy(go);
        }

        // Límites en el espacio del mundo de todos los Renderer de la jerarquía.
        private static Bounds CombinedBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(go.transform.position, Vector3.zero);
            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }
    }
}
