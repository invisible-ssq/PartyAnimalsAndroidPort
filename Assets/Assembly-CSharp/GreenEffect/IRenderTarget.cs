using UnityEngine;
using UnityEngine.Rendering;

namespace GreenEffect;

public interface IRenderTarget
{
	uint renderTextureID { get; }

	RenderPass renderPass { get; }

	bool enabled { get; set; }

	bool Execute(Camera camera, CommandBuffer renderCB, IEffectSystemRenderer effectRenderManager);
}
