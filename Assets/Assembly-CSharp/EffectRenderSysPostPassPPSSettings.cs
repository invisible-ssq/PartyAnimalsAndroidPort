using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(EffectRenderSysPostPassPPSRenderer), PostProcessEvent.BeforeStack, "EffectRenderSysPostPass", false)]
public sealed class EffectRenderSysPostPassPPSSettings : PostProcessEffectSettings
{
	[Header("Electric FX")]
	[ColorUsage(false, true)]
	public ColorParameter electricColor = new ColorParameter();
}
