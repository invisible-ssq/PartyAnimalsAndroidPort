using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class BaseArtSceneReferences : MonoBehaviour
{
	public List<LightProbeProxyVolume> lightProbeProxyVolumeList = new List<LightProbeProxyVolume>();

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.baseArtSceneReferences = this;
		}
	}

	private void SceneSaving(Scene scene, string path)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		bool flag = false;
		foreach (GameObject gameObject in rootGameObjects)
		{
			BaseArtSceneReferences component = gameObject.GetComponent<BaseArtSceneReferences>();
			if (component != null && component == this)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		Debug.LogFormat("[BaseArtSceneReferences] getReferences SceneSaving scene:{0}, path:{1}", scene.name, path);
		lightProbeProxyVolumeList.Clear();
		foreach (GameObject gameObject2 in rootGameObjects)
		{
			LightProbeProxyVolume[] componentsInChildren = gameObject2.GetComponentsInChildren<LightProbeProxyVolume>();
			foreach (LightProbeProxyVolume item in componentsInChildren)
			{
				lightProbeProxyVolumeList.Add(item);
			}
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.baseArtSceneReferences == this)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.baseArtSceneReferences = null;
		}
	}
}
