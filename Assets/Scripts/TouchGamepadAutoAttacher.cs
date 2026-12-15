using UnityEngine;

// Spawns a persistent TouchGamepad object at runtime so we don't have to
// edit the decompiled scene files (which may be binary UnityFS bundles).
public static class TouchGamepadAutoAttacher
{
	private static GameObject s_Instance;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Spawn()
	{
		if (FindObjectOfType<TouchGamepad>() != null)
		{
			return;
		}
		s_Instance = new GameObject("TouchGamepad");
		s_Instance.AddComponent<TouchGamepad>();
		DontDestroyOnLoad(s_Instance);
	}
}
