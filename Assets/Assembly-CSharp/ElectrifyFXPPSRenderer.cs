using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public sealed class ElectrifyFXPPSRenderer : PostProcessEffectRenderer<ElectrifyFXPPSSettings>
{
	public override void Release()
	{
		Shader.SetGlobalTexture("_ElectrifyMaskTex", null);
		Shader.SetGlobalTexture("_ElectrifySkeletonTex", null);
	}

	public override void Render(PostProcessRenderContext context)
	{
		PropertySheet propertySheet = context.propertySheets.Get(Shader.Find("Hidden/ElectrifyFX"));
		propertySheet.properties.SetColor("_BoneColor", base.settings._BoneColor);
		context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0);
	}
}
