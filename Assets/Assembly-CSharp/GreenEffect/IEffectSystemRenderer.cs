using UnityEngine;

namespace GreenEffect;

public interface IEffectSystemRenderer
{
	bool TryGetRenderPassTexture(RenderPass renderPass, uint rtID, out RenderTexture targetPassRT);

	bool GetRenderTextureActivity(RenderPass renderPass, uint rtID, out int activity);
}
