using UnityEngine;

public class FadeObjectManager : MonoBehaviour
{
	private static readonly int s_Cutoff = Shader.PropertyToID("_CutoutOpacity");

	public float fadeSpeed = 2.5f;

	private void Update()
	{
		if (FadeObjectSystem.SubscribedFadeRendererManagers.Count == 0)
		{
			return;
		}
		for (int i = 0; i < FadeObjectSystem.SubscribedFadeRendererManagers.Count; i++)
		{
			FadeObjectMeshrendererManager fadeObjectMeshrendererManager = FadeObjectSystem.SubscribedFadeRendererManagers[i];
			MaterialPropertyBlock fadeObjMaterialPropertyBlock = fadeObjectMeshrendererManager.fadeObjMaterialPropertyBlock;
			Renderer fadeObjMeshRenderer = fadeObjectMeshrendererManager.fadeObjMeshRenderer;
			fadeObjMeshRenderer.GetPropertyBlock(fadeObjMaterialPropertyBlock);
			float @float = fadeObjMaterialPropertyBlock.GetFloat(s_Cutoff);
			if (fadeObjectMeshrendererManager.fadeObjMeshrendererAccumulator >= 1)
			{
				if (@float < 1f)
				{
					fadeObjMaterialPropertyBlock.SetFloat(s_Cutoff, Mathf.Min(1f, @float + Time.deltaTime * fadeSpeed));
					fadeObjMeshRenderer.SetPropertyBlock(fadeObjMaterialPropertyBlock);
				}
			}
			else
			{
				if (@float > 0f)
				{
					fadeObjMaterialPropertyBlock.SetFloat(s_Cutoff, Mathf.Max(0f, @float - Time.deltaTime * fadeSpeed));
				}
				else
				{
					fadeObjMaterialPropertyBlock.Clear();
				}
				fadeObjMeshRenderer.SetPropertyBlock(fadeObjMaterialPropertyBlock);
			}
		}
	}
}
