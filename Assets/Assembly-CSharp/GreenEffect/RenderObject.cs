using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GreenEffect;

public class RenderObject : IRenderTarget, IConfigurableRenderer, IDisposable
{
	public Renderer[] renderer;

	public Material material;

	private Dictionary<string, IMaterialProperty> m_MaterialProperties;

	public uint renderTextureID { get; private set; }

	public RenderPass renderPass { get; private set; }

	public bool enabled { get; set; }

	public event Action<RenderObject, Camera> onWillExecute = delegate
	{
	};

	public bool Execute(Camera camera, CommandBuffer renderCB, IEffectSystemRenderer effectRenderManager)
	{
		if (material == null)
		{
			Debug.LogError("[RenderObject] no material !");
			return false;
		}
		Renderer[] array = renderer;
		if (array != null && array.Length == 0)
		{
			Debug.LogError("[RenderObject] no Renderer !");
			return false;
		}
		if (enabled)
		{
			try
			{
				this.onWillExecute(this, camera);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			for (int i = 0; i < renderer.Length; i++)
			{
				if (m_MaterialProperties != null)
				{
					foreach (KeyValuePair<string, IMaterialProperty> materialProperty in m_MaterialProperties)
					{
						materialProperty.Value.SetToMaterial(material);
					}
				}
				renderCB.DrawRenderer(renderer[i], material);
			}
		}
		return true;
	}

	public void SetMaterialProperty(IMaterialProperty materialProperty)
	{
		if (m_MaterialProperties == null)
		{
			m_MaterialProperties = new Dictionary<string, IMaterialProperty>();
		}
		if (m_MaterialProperties.ContainsKey(materialProperty.name))
		{
			m_MaterialProperties[materialProperty.name] = materialProperty;
		}
		else
		{
			m_MaterialProperties.Add(materialProperty.name, materialProperty);
		}
	}

	public RenderObject(Renderer[] renderer, Material material, RenderPass renderPass, uint rtID)
	{
		enabled = false;
		this.renderer = renderer;
		this.material = material;
		this.material.hideFlags = HideFlags.HideAndDontSave;
		this.renderPass = renderPass;
		renderTextureID = rtID;
	}

	public void Dispose()
	{
	}
}
