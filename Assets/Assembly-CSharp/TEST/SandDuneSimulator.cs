using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TEST;

public class SandDuneSimulator : MonoBehaviour
{
	[Serializable]
	public struct SetDataToRenderer
	{
		public Renderer renderer;

		public string normalHeightPropertyName;
	}

	public enum Resolution
	{
		_256 = 0x100,
		_512 = 0x200,
		_1024 = 0x400,
		_2048 = 0x800
	}

	public ComputeShader sandDuneCompute;

	public Texture2D whiteNoiseMap;

	[Header("Sand Map (R)")]
	public Texture2D sandMap;

	public Texture2D terrainMap;

	[Header("Basic Options")]
	public Resolution resolution = Resolution._512;

	[Range(0.25f, 4f)]
	public float sandDuneScale = 1f;

	[Space(10f)]
	[Range(0f, 360f)]
	public float windAngle = 100f;

	[Range(0f, 5f)]
	public float windSpeed = 2.5f;

	[Range(0.02f, 0.2f)]
	public float sandDropDamping = 0.08f;

	[Space(10f)]
	[Range(0f, 0.5f)]
	public float sandPickAmount = 0.4f;

	[Range(0.001f, 0.1f)]
	public float moveSpeed = 0.06f;

	public bool createSand = true;

	[Header("Set Normal-Height Result To Renderer")]
	public List<SetDataToRenderer> SetToRenderer;

	[Header("Debug")]
	[SerializeField]
	private RenderTexture m_DuneHeight;

	[SerializeField]
	private RenderTexture m_DuneWindForce;

	[SerializeField]
	private RenderTexture m_SandDuneNormalHeightMap;

	public Vector2 windDirection
	{
		get
		{
			float num = windAngle / 360f;
			return new Vector2(Mathf.Cos(num * (float)Math.PI * 2f), Mathf.Sin(num * (float)Math.PI * 2f)) * windSpeed;
		}
	}

	private int m_Resolution => (int)resolution;

	private void Reset()
	{
		sandDuneCompute = Resources.Load<ComputeShader>("SandDuneCompute");
	}

	private void OnEnable()
	{
		if (sandDuneCompute == null)
		{
			sandDuneCompute = Resources.Load<ComputeShader>("SandDuneCompute");
		}
		if (m_DuneHeight == null)
		{
			m_DuneHeight = new RenderTexture(m_Resolution, m_Resolution, 0, RenderTextureFormat.RFloat);
			m_DuneHeight.useMipMap = false;
			m_DuneHeight.enableRandomWrite = true;
			m_DuneHeight.Create();
			if (sandMap != null)
			{
				Graphics.Blit(sandMap, m_DuneHeight);
			}
		}
		if (m_SandDuneNormalHeightMap == null)
		{
			m_SandDuneNormalHeightMap = new RenderTexture(m_Resolution, m_Resolution, 0, RenderTextureFormat.ARGBFloat);
			m_SandDuneNormalHeightMap.useMipMap = false;
			m_SandDuneNormalHeightMap.autoGenerateMips = false;
			m_SandDuneNormalHeightMap.enableRandomWrite = true;
			m_SandDuneNormalHeightMap.Create();
		}
		if (m_DuneWindForce == null)
		{
			m_DuneWindForce = new RenderTexture(m_DuneHeight.descriptor);
			m_DuneWindForce.useMipMap = false;
			m_DuneWindForce.enableRandomWrite = true;
			m_DuneWindForce.Create();
			GameObject gameObject = GameObject.Find("Canvas/DebugImg_Normal");
			if (gameObject != null)
			{
				gameObject.GetComponent<RawImage>().texture = m_SandDuneNormalHeightMap;
			}
			GameObject gameObject2 = GameObject.Find("Canvas/DebugImg_Force");
			if (gameObject2 != null)
			{
				gameObject2.GetComponent<RawImage>().texture = m_DuneWindForce;
			}
			GameObject gameObject3 = GameObject.Find("Canvas/DebugImg_Height");
			if (gameObject3 != null)
			{
				gameObject3.GetComponent<RawImage>().texture = m_DuneHeight;
			}
		}
	}

	private void OnDisable()
	{
		if (sandDuneCompute != null)
		{
			Resources.UnloadAsset(sandDuneCompute);
		}
		if (m_DuneHeight == null)
		{
			m_DuneHeight.Release();
			UnityEngine.Object.DestroyImmediate(m_DuneHeight);
		}
		if (m_DuneWindForce == null)
		{
			m_DuneWindForce.Release();
			UnityEngine.Object.DestroyImmediate(m_DuneWindForce);
		}
		if (m_SandDuneNormalHeightMap != null)
		{
			m_SandDuneNormalHeightMap.Release();
			UnityEngine.Object.DestroyImmediate(m_SandDuneNormalHeightMap);
		}
	}

	private Vector4 GetTexelSize(Texture texture)
	{
		return new Vector4(1f / (float)texture.width, 1f / (float)texture.height, texture.width, texture.height);
	}

	private void FixedUpdate()
	{
		if (sandDuneCompute != null && m_DuneHeight != null)
		{
			int kernelIndex = sandDuneCompute.FindKernel("CS_CreateSand");
			int kernelIndex2 = sandDuneCompute.FindKernel("CS_RenderWindForceMap");
			int kernelIndex3 = sandDuneCompute.FindKernel("CS_MoveSand");
			int kernelIndex4 = sandDuneCompute.FindKernel("CS_SandDuneHeightToSurNormal");
			if (whiteNoiseMap != null)
			{
				Vector4 texelSize = GetTexelSize(whiteNoiseMap);
				sandDuneCompute.SetVector("_NoiseMap_TexelSize", texelSize);
				sandDuneCompute.SetTexture(kernelIndex, "_NoiseMap", whiteNoiseMap);
				sandDuneCompute.SetTexture(kernelIndex2, "_NoiseMap", whiteNoiseMap);
				sandDuneCompute.SetTexture(kernelIndex3, "_NoiseMap", whiteNoiseMap);
			}
			Vector4 val = new Vector4(Time.time, Time.time * 2f, Time.unscaledTime, Time.deltaTime);
			sandDuneCompute.SetVector("_Time", val);
			sandDuneCompute.SetFloat("_SandDuneScale", sandDuneScale);
			sandDuneCompute.SetFloat("_SandAmount", sandPickAmount);
			sandDuneCompute.SetVector("_WindDirection", windDirection);
			sandDuneCompute.SetFloat("_SandDorpDamping", sandDropDamping);
			Vector4 texelSize2 = GetTexelSize(m_DuneHeight);
			sandDuneCompute.SetVector("Result_TexelSize", texelSize2);
			sandDuneCompute.SetTexture(0, "SandDuneHeightMap", m_DuneHeight);
			Graphics.ClearRandomWriteTargets();
			if (createSand)
			{
				Graphics.SetRandomWriteTarget(0, m_DuneHeight);
				sandDuneCompute.Dispatch(kernelIndex, m_DuneHeight.width / 8, m_DuneHeight.height / 8, 1);
				Graphics.ClearRandomWriteTargets();
			}
			Graphics.SetRandomWriteTarget(0, m_DuneWindForce);
			RenderTexture temporary = RenderTexture.GetTemporary(m_DuneHeight.descriptor);
			temporary.wrapMode = TextureWrapMode.Repeat;
			Graphics.Blit(m_DuneHeight, temporary);
			sandDuneCompute.SetTexture(kernelIndex4, "_HeightTexture", temporary);
			texelSize2 = GetTexelSize(temporary);
			sandDuneCompute.SetVector("_HeightTexture_TexelSize", texelSize2);
			sandDuneCompute.SetTexture(kernelIndex4, "SandDuneNormalHeightMap", m_SandDuneNormalHeightMap);
			Graphics.SetRandomWriteTarget(0, m_SandDuneNormalHeightMap);
			sandDuneCompute.Dispatch(kernelIndex4, m_SandDuneNormalHeightMap.width / 8, m_SandDuneNormalHeightMap.height / 8, 1);
			Graphics.ClearRandomWriteTargets();
			sandDuneCompute.SetTexture(kernelIndex2, "_SandDuneHeightCopy", temporary);
			sandDuneCompute.SetTexture(kernelIndex2, "SandDuneHeightMap", m_DuneHeight);
			sandDuneCompute.SetTexture(kernelIndex2, "SandDuneNormalHeightMap", m_SandDuneNormalHeightMap);
			sandDuneCompute.SetTexture(kernelIndex2, "SandDuneWindForceMap", m_DuneWindForce);
			texelSize2 = GetTexelSize(temporary);
			sandDuneCompute.SetVector("_SandDuneHeightCopy_TexelSize", texelSize2);
			sandDuneCompute.Dispatch(kernelIndex2, m_DuneWindForce.width / 8, m_DuneWindForce.height / 8, 1);
			Graphics.ClearRandomWriteTargets();
			sandDuneCompute.SetFloat("_MoveAmount", moveSpeed);
			Graphics.SetRandomWriteTarget(0, m_DuneHeight);
			sandDuneCompute.SetTexture(kernelIndex3, "SandDuneHeightMap", m_DuneHeight);
			sandDuneCompute.SetTexture(kernelIndex3, "_WindForceMap", m_DuneWindForce);
			sandDuneCompute.SetTexture(kernelIndex3, "SandDuneNormalHeightMap", m_SandDuneNormalHeightMap);
			texelSize2 = GetTexelSize(m_DuneWindForce);
			sandDuneCompute.SetVector("_WindForceMap_TexelSize", texelSize2);
			sandDuneCompute.Dispatch(kernelIndex3, m_DuneHeight.width / 8, m_DuneHeight.height / 8, 1);
			Graphics.ClearRandomWriteTargets();
			RenderTexture.ReleaseTemporary(temporary);
			foreach (SetDataToRenderer item in SetToRenderer)
			{
				if (item.renderer != null && !string.IsNullOrEmpty(item.normalHeightPropertyName))
				{
					MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
					item.renderer.GetPropertyBlock(materialPropertyBlock);
					materialPropertyBlock.SetTexture(item.normalHeightPropertyName, m_SandDuneNormalHeightMap);
					item.renderer.SetPropertyBlock(materialPropertyBlock);
				}
			}
		}
		Debug.DrawRay(base.transform.position, base.transform.TransformVector(new Vector3(windDirection.x, 0f, windDirection.y)));
	}
}
