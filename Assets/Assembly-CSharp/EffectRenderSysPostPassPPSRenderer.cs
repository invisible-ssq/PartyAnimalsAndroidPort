using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public sealed class EffectRenderSysPostPassPPSRenderer : PostProcessEffectRenderer<EffectRenderSysPostPassPPSSettings>
{
	public override void Release()
	{
		Shader.SetGlobalTexture("_ElectrifyMaskTex", null);
		Shader.SetGlobalTexture("_ElectrifySkeletonTex", null);
	}

	public override void Render(PostProcessRenderContext context)
	{
		if (!Application.isPlaying)
		{
			context.command.Blit(context.source, context.destination);
			return;
		}
		PropertySheet propertySheet = context.propertySheets.Get(Shader.Find("Hidden/EffectRenderSysPostPass"));
		propertySheet.properties.SetColor(Shader.PropertyToID("_ElectricColor"), base.settings.electricColor);
		context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0);
	}
}
