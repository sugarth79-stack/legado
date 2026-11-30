using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using WorldBootstrap = Legado.Client.World.WorldBootstrap;

namespace Legado.Client.Editor
{
    /// <summary>
    /// Configura el proyecto por código para no escribir a mano el YAML de Unity:
    /// asset de URP, Input System como único manejador de entrada, escena principal
    /// y escenas de build. Es idempotente: se puede ejecutar tantas veces como haga falta.
    /// Uso: menú "Legado/Configurar proyecto" o
    /// <c>-batchmode -executeMethod Legado.Client.Editor.ProjectSetup.Run -quit</c>.
    /// </summary>
    public static class ProjectSetup
    {
        public const string SettingsFolder = "Assets/Settings";
        public const string ScenesFolder = "Assets/Scenes";
        public const string PipelineAssetPath = SettingsFolder + "/UniversalRP.asset";
        public const string RendererDataPath = SettingsFolder + "/UniversalRP_Renderer.asset";
        public const string MainScenePath = ScenesFolder + "/Main.unity";
        public const string BootstrapObjectName = "WorldBootstrap";
        public const string BootstrapTypeName = "Legado.Client.World.WorldBootstrap";

        // Modelos de Kenney (importados por glTFast) que WorldBootstrap usa; si faltan, usa primitivas.
        public const string KenneyFolder = "Assets/Art/Kenney/Starter-Kit-3D-Platformer";
        public const string CharacterModelPath = KenneyFolder + "/character.glb";
        public const string GroundModelPath = KenneyFolder + "/platform-large.glb";
        public static readonly string[] DecorationModelPaths =
        {
            KenneyFolder + "/grass.glb",
            KenneyFolder + "/grass-small.glb",
            KenneyFolder + "/flag.glb",
            KenneyFolder + "/platform.glb",
        };

        // Valor de PlayerSettings.activeInputHandler: 0 = Input Manager antiguo, 1 = Input System, 2 = ambos.
        private const int InputSystemOnly = 1;

        [MenuItem("Legado/Configurar proyecto")]
        public static void Run()
        {
            EnsureFolder(SettingsFolder);
            EnsureFolder(ScenesFolder);

            var pipeline = EnsurePipelineAsset();
            AssignPipeline(pipeline);
            SetInputSystemOnly();
            EnsureMainScene();
            SetBuildScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ProjectSetup] Proyecto configurado.");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            var name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static UniversalRenderPipelineAsset EnsurePipelineAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            if (existing != null)
                return existing;

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererDataPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererDataPath);
            }

            var pipeline = UniversalRenderPipelineAsset.Create(rendererData);
            AssetDatabase.CreateAsset(pipeline, PipelineAssetPath);
            AssetDatabase.SaveAssets();
            return pipeline;
        }

        private static void AssignPipeline(RenderPipelineAsset pipeline)
        {
            if (GraphicsSettings.defaultRenderPipeline != pipeline)
                GraphicsSettings.defaultRenderPipeline = pipeline;

            // QualitySettings.renderPipeline solo afecta al nivel de calidad activo:
            // se recorre cada nivel y al final se restaura el original.
            var original = QualitySettings.GetQualityLevel();
            for (var level = 0; level < QualitySettings.names.Length; level++)
            {
                QualitySettings.SetQualityLevel(level, false);
                if (QualitySettings.renderPipeline != pipeline)
                    QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(original, false);
        }

        private static void SetInputSystemOnly()
        {
            // Unity 6 no expone una API pública para el manejador de entrada activo;
            // se modifica la propiedad serializada de PlayerSettings. En el editor
            // interactivo el cambio exige reiniciar Unity para surtir efecto.
            var playerSettings = Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings");
            if (playerSettings == null)
            {
                Debug.LogWarning("[ProjectSetup] No se encontró PlayerSettings; no se fijó el manejador de entrada.");
                return;
            }

            var serialized = new SerializedObject(playerSettings);
            var property = serialized.FindProperty("activeInputHandler");
            if (property == null)
            {
                Debug.LogWarning("[ProjectSetup] PlayerSettings no tiene 'activeInputHandler'; no se fijó el manejador de entrada.");
                return;
            }

            if (property.intValue == InputSystemOnly)
                return;

            property.intValue = InputSystemOnly;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            Debug.LogWarning("[ProjectSetup] Input System fijado como único manejador de entrada. Reinicia el editor para aplicarlo.");
        }

        private static void EnsureMainScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[ProjectSetup] Cancelado por el usuario: no se tocó la escena principal.");
                return;
            }

            Scene scene;
            if (File.Exists(MainScenePath))
                scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            else
                scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var bootstrap = scene.GetRootGameObjects().FirstOrDefault(go => go.name == BootstrapObjectName);
            if (bootstrap == null)
                bootstrap = new GameObject(BootstrapObjectName);

            var bootstrapType = FindBootstrapType();
            if (bootstrapType == null)
                Debug.LogWarning("[ProjectSetup] No existe el tipo " + BootstrapTypeName + "; la escena queda sin él.");
            else
            {
                var component = bootstrap.GetComponent(bootstrapType);
                if (component == null)
                    component = bootstrap.AddComponent(bootstrapType);
                AssignModels(component);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, MainScenePath))
                throw new InvalidOperationException("No se pudo guardar la escena " + MainScenePath);
        }

        // Asigna los modelos glb a los campos públicos de WorldBootstrap. Idempotente: siempre
        // deja los mismos valores. Un modelo que no se pueda cargar queda a null (primitivas).
        private static void AssignModels(Component bootstrap)
        {
            var serialized = new SerializedObject(bootstrap);
            SetReference(serialized, nameof(WorldBootstrap.characterPrefab), CharacterModelPath);
            SetReference(serialized, nameof(WorldBootstrap.groundPrefab), GroundModelPath);

            var decorations = serialized.FindProperty(nameof(WorldBootstrap.decorationPrefabs));
            if (decorations == null || !decorations.isArray)
            {
                Debug.LogWarning("[ProjectSetup] WorldBootstrap no tiene 'decorationPrefabs'.");
            }
            else
            {
                decorations.arraySize = DecorationModelPaths.Length;
                for (var i = 0; i < DecorationModelPaths.Length; i++)
                    decorations.GetArrayElementAtIndex(i).objectReferenceValue = LoadModel(DecorationModelPaths[i]);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetReference(SerializedObject serialized, string field, string assetPath)
        {
            var property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogWarning("[ProjectSetup] WorldBootstrap no tiene '" + field + "'.");
                return;
            }
            property.objectReferenceValue = LoadModel(assetPath);
        }

        private static GameObject LoadModel(string assetPath)
        {
            // glTFast importa cada .glb con un GameObject como objeto principal del asset.
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (model == null)
                Debug.LogWarning("[ProjectSetup] No se pudo cargar " + assetPath + "; se usarán primitivas.");
            return model;
        }

        private static Type FindBootstrapType()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(BootstrapTypeName, false);
                if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
                    return type;
            }
            return null;
        }

        private static void SetBuildScenes()
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MainScenePath, true) };
        }
    }
}
