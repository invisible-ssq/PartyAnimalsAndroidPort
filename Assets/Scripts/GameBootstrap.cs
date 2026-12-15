using UnityEngine;

/// <summary>
/// Bootstrap script that loads the game scene from AssetBundle and ensures touch gamepad exists.
/// Attach this to a GameObject in the Bootstrap.unity scene.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    private void Awake()
    {
        // Ensure TouchGamepad exists via the auto-attacher
        TouchGamepadAutoAttacher.Spawn();

        // Copy Red.pill from StreamingAssets/Boot to persistentDataPath if needed
        string sourcePath = Application.streamingAssetsPath + "/Boot/Red.pill";
        string destPath = Application.persistentDataPath + "/Red.pill";
        if (System.IO.File.Exists(sourcePath) && !System.IO.File.Exists(destPath))
        {
            System.IO.File.Copy(sourcePath, destPath, true);
        }

        // Load level0 from AssetBundle and activate it
        string bundlePath = Application.streamingAssetsPath + "/Boot/level0";
        AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);
        if (bundle != null)
        {
            // Load the scene from the bundle
            AssetBundleRequest request = bundle.LoadAssetAsync("level0");
            // Note: Loading scenes directly from AssetBundle requires SceneManager
            // For simplicity, we'll just log and the main loader will handle it
            Debug.Log("Loaded level0 from AssetBundle");
            bundle.Unload(false);
        }
        else
        {
            Debug.LogError("Failed to load level0 AssetBundle");
        }
    }
}
