using UnityEngine;

[RequireComponent(typeof(Camera))]
public class DisableReflectionProbesOnRender : MonoBehaviour
{
	private void OnPreCull()
	{
		if (ReflectionProbesInScene.GetInstance() != null)
		{
			ReflectionProbesInScene.GetInstance().DisableReflectionProbes();
		}
	}

	private void OnPostRender()
	{
		if (ReflectionProbesInScene.GetInstance() != null)
		{
			ReflectionProbesInScene.GetInstance().EnableReflectionProbes();
		}
	}
}
