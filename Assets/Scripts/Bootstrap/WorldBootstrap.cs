using System.Collections.Generic;
using UnityEngine;
using ProjectOrigin.Input;
using ProjectOrigin.Interaction;
using ProjectOrigin.Performance;
using ProjectOrigin.Player;
using ProjectOrigin.UI;
using ProjectOrigin.World;

namespace ProjectOrigin.Bootstrap
{
    /// <summary>Creates the self-contained greybox encounter until authored scenes/prefabs replace it.</summary>
    public sealed class WorldBootstrap : MonoBehaviour
    {
        private static bool _created;
        private readonly Dictionary<Color32, Material> _sharedMaterials = new Dictionary<Color32, Material>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateRuntime()
        {
            if (_created) return;
            _created = true;
            var root = new GameObject("PROJECT ORIGIN Runtime");
            DontDestroyOnLoad(root);
            root.AddComponent<WorldBootstrap>().Build();
        }

        private void OnDestroy()
        {
            _created = false;
            foreach (var material in _sharedMaterials.Values)
            {
                if (material != null) Destroy(material);
            }
            _sharedMaterials.Clear();
        }

        private void Build()
        {
            Application.targetFrameRate = 30;
            QualitySettings.vSyncCount = 0;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.004f;
            RenderSettings.fogColor = new Color(.45f, .57f, .61f);
            RenderSettings.ambientLight = new Color(.42f, .46f, .48f);

            var lightObject = new GameObject("Late afternoon sun");
            lightObject.transform.SetParent(transform, false);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(42f, -28f, 0f);

            var ground = Primitive(PrimitiveType.Plane, "Saltgrass basin", new Vector3(0, -.15f, 0), new Vector3(24, 1, 24), new Color(.34f, .39f, .31f));
            ground.isStatic = true;
            Primitive(PrimitiveType.Cube, "Broken causeway", new Vector3(0, .05f, 9), new Vector3(3.4f, .18f, 18), new Color(.43f, .42f, .36f)).isStatic = true;
            CreateRidge(new Vector3(-9, 1.3f, 5), new Vector3(5, 2.6f, 16), new Color(.31f, .34f, .32f));
            CreateRidge(new Vector3(10, 1.0f, 12), new Vector3(4, 2f, 12), new Color(.39f, .37f, .32f));
            for (var i = 0; i < 9; i++)
            {
                var x = Mathf.Sin(i * 1.8f) * 12f;
                var z = Mathf.Cos(i * 1.3f) * 13f;
                var rock = Primitive(PrimitiveType.Sphere, "Weathered basalt", new Vector3(x, .45f, z), new Vector3(.8f + (i % 3) * .35f, .8f, .9f), new Color(.28f, .31f, .3f));
                rock.transform.rotation = Quaternion.Euler(i * 11f, i * 37f, i * 9f);
                rock.isStatic = true;
            }

            var player = new GameObject("Player - Wayfinder");
            player.transform.SetParent(transform, false);
            player.transform.position = new Vector3(0, .1f, -3f);
            var capsule = player.AddComponent<CharacterController>();
            capsule.height = 1.8f; capsule.radius = .34f; capsule.center = new Vector3(0, .9f, 0); capsule.stepOffset = .3f;
            var body = Primitive(PrimitiveType.Capsule, "Wayfinder placeholder", player.transform.position + Vector3.up, new Vector3(.68f, .9f, .68f), new Color(.18f, .36f, .42f));
            Object.Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(player.transform, true);
            var input = player.AddComponent<PlayerInputReader>();
            var motor = player.AddComponent<ThirdPersonMotor>();
            var scanner = player.AddComponent<InteractionScanner>();

            var cameraObject = new GameObject("Third Person Camera");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 62f;
            camera.nearClipPlane = .08f;
            camera.farClipPlane = 220f;
            var cameraRig = cameraObject.AddComponent<ThirdPersonCamera>();
            cameraRig.Configure(player.transform, input);
            motor.Configure(input, cameraRig);
            scanner.Configure(camera, input);

            CreateMarker(new Vector3(0, .95f, 6f), "first_resonance", "The First Resonance");
            CreateMarker(new Vector3(-8, .95f, 15f), "watcher_stone", "Watcher Stone");
            var hud = player.AddComponent<OriginHUD>(); hud.Configure(scanner);
            gameObject.AddComponent<PerformanceMonitor>();
        }

        private void CreateRidge(Vector3 position, Vector3 scale, Color color)
        {
            var ridge = Primitive(PrimitiveType.Cube, "Layered ridge placeholder", position, scale, color);
            ridge.transform.rotation = Quaternion.Euler(0, 17f, 7f);
            ridge.isStatic = true;
        }

        private void CreateMarker(Vector3 position, string id, string title)
        {
            var marker = Primitive(PrimitiveType.Cylinder, "Resonance marker - " + title, position, new Vector3(.48f, .95f, .48f), new Color(.18f, .68f, .66f));
            var glow = marker.AddComponent<Light>(); glow.type = LightType.Point; glow.range = 5f; glow.intensity = 1.25f; glow.color = new Color(.26f, .9f, .83f);
            var behaviour = marker.AddComponent<ResonanceMarker>(); behaviour.Configure(id, title);
        }

        private GameObject Primitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(transform, true);
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = GetSharedMaterial(color);
            return obj;
        }

        private Material GetSharedMaterial(Color color)
        {
            var key = (Color32)color;
            if (_sharedMaterials.TryGetValue(key, out var existing)) return existing;

            // Match the active pipeline: package installation alone does not activate URP.
            var shaderName = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null
                ? "Universal Render Pipeline/Lit"
                : "Standard";
            var shader = Shader.Find(shaderName) ?? Shader.Find("Standard");
            if (shader == null)
            {
                Debug.LogError("PROJECT ORIGIN could not find a supported material shader.");
                return null;
            }
            var material = new Material(shader) { name = "Runtime Greybox " + key, color = color };
            _sharedMaterials.Add(key, material);
            return material;
        }
    }
}
