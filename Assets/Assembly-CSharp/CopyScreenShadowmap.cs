using UnityEngine;
using UnityEngine.Rendering;

public class CopyScreenShadowmap : MonoBehaviour
{
	private CommandBuffer m_CopyShadowmapCMD;

	public RenderTexture shadowmap;

	private Light m_Light;

	private void Start()
	{
		m_Light = GetComponent<Light>();
		shadowmap = RenderTexture.GetTemporary(Screen.width / 2, Screen.height / 2, 0, RenderTextureFormat.ARGBHalf);
		shadowmap.Create();
		m_CopyShadowmapCMD = new CommandBuffer();
		m_CopyShadowmapCMD.name = "__CopyShadowmapCMD__";
		m_CopyShadowmapCMD.Blit(BuiltinRenderTextureType.CurrentActive, shadowmap);
		m_Light.AddCommandBuffer(LightEvent.AfterScreenspaceMask, m_CopyShadowmapCMD);
		Shader.SetGlobalTexture("_ShadowTexture", shadowmap);
	}

	private void OnDisable()
	{
		Object.DestroyImmediate(shadowmap);
		m_Light.RemoveCommandBuffer(LightEvent.AfterScreenspaceMask, m_CopyShadowmapCMD);
		m_CopyShadowmapCMD.Dispose();
	}
}
