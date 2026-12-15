using System.Collections.Generic;
using UnityEngine;

public class NeedFadeObj : MonoBehaviour
{
	public bool isFading;

	public Renderer[] m_Renderers;

	private List<Renderer> m_NoneEmptyRenderers = new List<Renderer>();

	private float m_FadeSpeed = 2.5f;

	private List<MaterialPropertyBlock> m_MaterialPropertyBlocks = new List<MaterialPropertyBlock>();

	private static readonly int s_Cutoff = Shader.PropertyToID("_Cutoff");

	private int collidersCollidedWithCameraCount = 0;

	private LayerMask hideOBjectsLayer;

	private void Start()
	{
		if (m_Renderers != null)
		{
			for (int i = 0; i < m_Renderers.Length; i++)
			{
				if (m_Renderers[i] != null)
				{
					m_MaterialPropertyBlocks.Add(new MaterialPropertyBlock());
					m_NoneEmptyRenderers.Add(m_Renderers[i]);
				}
			}
		}
		hideOBjectsLayer = LayerMask.NameToLayer("HideObjects");
	}

	private void Update()
	{
		if (m_MaterialPropertyBlocks == null)
		{
			return;
		}
		for (int i = 0; i < m_MaterialPropertyBlocks.Count; i++)
		{
			Renderer renderer = m_NoneEmptyRenderers[i];
			MaterialPropertyBlock materialPropertyBlock = m_MaterialPropertyBlocks[i];
			renderer.GetPropertyBlock(materialPropertyBlock);
			float @float = materialPropertyBlock.GetFloat(s_Cutoff);
			if (isFading)
			{
				if (@float < 1f)
				{
					materialPropertyBlock.SetFloat(s_Cutoff, Mathf.Min(1f, @float + Time.deltaTime * m_FadeSpeed));
					renderer.SetPropertyBlock(materialPropertyBlock);
				}
			}
			else
			{
				if (@float > 0f)
				{
					materialPropertyBlock.SetFloat(s_Cutoff, Mathf.Max(0f, @float - Time.deltaTime * m_FadeSpeed));
				}
				else
				{
					materialPropertyBlock.Clear();
				}
				renderer.SetPropertyBlock(materialPropertyBlock);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == (int)hideOBjectsLayer)
		{
			collidersCollidedWithCameraCount++;
			isFading = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == (int)hideOBjectsLayer)
		{
			collidersCollidedWithCameraCount--;
			if (collidersCollidedWithCameraCount <= 0)
			{
				collidersCollidedWithCameraCount = 0;
				isFading = false;
			}
		}
	}
}
