using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenEffect;

public class MaskRenderUtility : IDisposable
{
	private const string maskShaderName = "Hidden/CharacterSkinMask";

	public const RenderPass defaultMaskPass = RenderPass.Pass0;

	public const uint defaultMaskRTIndex = 0u;

	private List<RenderObject> customPassRenderers;

	private Dictionary<uint, List<Renderer>> m_MaskRenderers;

	private Dictionary<Renderer, List<object>> m_RenderReliedTable;

	private static MaskRenderUtility _instance;

	private Material maskMaterial;

	private static MaskRenderUtility instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MaskRenderUtility();
			}
			return _instance;
		}
	}

	private MaskRenderUtility()
	{
		m_MaskRenderers = new Dictionary<uint, List<Renderer>>();
		maskMaterial = new Material(Shader.Find("Hidden/CharacterSkinMask"));
		m_RenderReliedTable = new Dictionary<Renderer, List<object>>();
		customPassRenderers = new List<RenderObject>();
		_instance = this;
	}

	private RenderObject AllocRenderObject(uint rtIndex)
	{
		RenderObject renderObject = null;
		for (int i = 0; i < customPassRenderers.Count; i++)
		{
			if (customPassRenderers[i].renderTextureID == rtIndex)
			{
				renderObject = customPassRenderers[i];
				break;
			}
		}
		if (renderObject == null)
		{
			renderObject = new RenderObject(new Renderer[0], maskMaterial, RenderPass.Pass0, rtIndex);
			renderObject.enabled = false;
			AutoCreateSingleton<EffectSystem>.singleton.Add(renderObject);
			customPassRenderers.Add(renderObject);
		}
		return renderObject;
	}

	public static RenderObject BeginDrawMask(Renderer[] renderers, object relied, uint rtIndex = 0u)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderers[i] == null)
			{
				continue;
			}
			if (!instance.m_RenderReliedTable.ContainsKey(renderers[i]))
			{
				instance.m_RenderReliedTable.Add(renderers[i], new List<object>());
			}
			if (!instance.m_RenderReliedTable[renderers[i]].Contains(relied))
			{
				instance.m_RenderReliedTable[renderers[i]].Add(relied);
				if (!instance.m_MaskRenderers.ContainsKey(rtIndex))
				{
					instance.m_MaskRenderers.Add(rtIndex, new List<Renderer>());
				}
				if (!instance.m_MaskRenderers[rtIndex].Contains(renderers[i]))
				{
					instance.m_MaskRenderers[rtIndex].Add(renderers[i]);
				}
			}
		}
		RenderObject renderObject = instance.AllocRenderObject(rtIndex);
		renderObject.renderer = instance.m_MaskRenderers[rtIndex].ToArray();
		if (renderObject.renderer.Length != 0)
		{
			renderObject.enabled = true;
		}
		return renderObject;
	}

	public static void StopDrawMask(Renderer[] renderers, object relied, uint rtIndex = 0u)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderers[i] == null)
			{
				continue;
			}
			if (!instance.m_RenderReliedTable.ContainsKey(renderers[i]))
			{
				instance.m_RenderReliedTable.Add(renderers[i], new List<object>());
			}
			if (instance.m_RenderReliedTable[renderers[i]].Contains(relied))
			{
				instance.m_RenderReliedTable[renderers[i]].Remove(relied);
			}
			if (instance.m_RenderReliedTable[renderers[i]].Count <= 0)
			{
				if (!instance.m_MaskRenderers.ContainsKey(rtIndex))
				{
					instance.m_MaskRenderers.Add(rtIndex, new List<Renderer>());
				}
				if (instance.m_MaskRenderers[rtIndex].Contains(renderers[i]))
				{
					instance.m_MaskRenderers[rtIndex].Remove(renderers[i]);
				}
			}
			else
			{
				Debug.Log("Stop Drawing request canceled ,cause there are another object(s) are using the mask");
			}
		}
		RenderObject renderObject = instance.AllocRenderObject(rtIndex);
		renderObject.renderer = instance.m_MaskRenderers[rtIndex].ToArray();
		if (renderObject.renderer.Length == 0)
		{
			renderObject.enabled = false;
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < customPassRenderers.Count; i++)
		{
			customPassRenderers[i].Dispose();
		}
		customPassRenderers = null;
		m_MaskRenderers = null;
		m_RenderReliedTable = null;
		_instance = null;
		UnityEngine.Object.DestroyImmediate(maskMaterial);
		Debug.Log("Disposed");
	}
}
