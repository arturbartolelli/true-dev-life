using TrueDevLife.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TrueDevLife.UI
{
    /// <summary>Remapeamento azul/laranja do mundo renderizado pela câmera URP.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class AccessibilityColorFilter : MonoBehaviour
    {
        Volume volume;
        VolumeProfile profile;
        UniversalAdditionalCameraData cameraData;
        bool originalPostProcessing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= SceneLoaded;
            SceneManager.sceneLoaded += SceneLoaded;
            InstallCameras();
        }

        static void SceneLoaded(Scene scene, LoadSceneMode mode) => InstallCameras();
        static void InstallCameras()
        {
            foreach (var camera in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (camera.cameraType == CameraType.Game && !camera.TryGetComponent<AccessibilityColorFilter>(out _))
                    camera.gameObject.AddComponent<AccessibilityColorFilter>();
        }

        void Awake()
        {
            cameraData = GetComponent<Camera>().GetUniversalAdditionalCameraData();
            originalPostProcessing = cameraData.renderPostProcessing;
            var root = new GameObject("Accessibility Color Volume");
            root.transform.SetParent(transform, false);
            // Escolhe uma camada já consultada pela câmera, sem alterar a máscara da cena.
            int mask = cameraData.volumeLayerMask;
            int layer = 0;
            if (mask != 0) while ((mask & (1 << layer)) == 0 && layer < 31) layer++;
            root.layer = layer;
            volume = root.AddComponent<Volume>();
            volume.isGlobal = true; volume.priority = 10000;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Accessibility Color Profile (runtime)";
            var mixer = profile.Add<ChannelMixer>(true);
            // Mantém o branco neutro; separa vermelho/verde em laranja/azul.
            mixer.redOutRedIn.Override(75); mixer.redOutGreenIn.Override(25); mixer.redOutBlueIn.Override(0);
            mixer.greenOutRedIn.Override(45); mixer.greenOutGreenIn.Override(35); mixer.greenOutBlueIn.Override(20);
            mixer.blueOutRedIn.Override(10); mixer.blueOutGreenIn.Override(55); mixer.blueOutBlueIn.Override(35);
            volume.sharedProfile = profile;
        }

        void OnEnable() { GameSettings.Changed += Refresh; Refresh(); }
        void OnDisable()
        {
            GameSettings.Changed -= Refresh;
            if (volume != null) volume.weight = 0;
            if (cameraData != null) cameraData.renderPostProcessing = originalPostProcessing;
        }
        void Refresh()
        {
            bool enabled = GameSettings.ColorblindPalette;
            if (volume != null) volume.weight = enabled ? 1 : 0;
            if (cameraData != null) cameraData.renderPostProcessing = enabled || originalPostProcessing;
        }
        void OnDestroy()
        {
            if (profile == null) return;
            foreach (var component in profile.components) Destroy(component);
            Destroy(profile);
        }
    }
}
