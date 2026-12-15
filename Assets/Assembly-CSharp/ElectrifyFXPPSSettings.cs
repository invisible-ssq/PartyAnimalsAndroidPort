using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(ElectrifyFXPPSRenderer), PostProcessEvent.BeforeStack, "ElectrifyFX", false)]
public sealed class ElectrifyFXPPSSettings : PostProcessEffectSettings
{
	[Tooltip("Bone Color")]
	[ColorUsage(true, true)]
	public ColorParameter _BoneColor = new ColorParameter
	{
		value = new Color(0f, 0.4750581f, 1f, 0f)
	};
}
