using System;

namespace GreenEffect;

[Serializable]
public struct EffectSystemRenderTextureIdentify
{
	public RenderPass pass;

	public int renderTextureID;

	public string globalTextureName;
}
