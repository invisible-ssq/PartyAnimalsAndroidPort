using System;
using UnityEngine;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Off,
	QualityLevel.Low,
	QualityLevel.Medium,
	QualityLevel.High
})]
public class SsrPreset : BasePreset
{
	[SerializeField]
	[Range(0.25f, 2f)]
	private float m_Quality = 1f;

	[SerializeField]
	[Range(-5f, 3f)]
	private int m_MipmapOffset = 0;

	[SerializeField]
	[Range(8f, 128f)]
	private int m_RaySteps = 50;

	[SerializeField]
	[Range(0.005f, 1f)]
	private float m_StepLength = 0.2f;

	[SerializeField]
	[Range(0.1f, 1.5f)]
	private float m_ReflectionIntensity = 1f;

	[SerializeField]
	[Range(0.5f, 1.5f)]
	private float m_SmothnessOverride = 1f;

	[SerializeField]
	private bool m_FastMode = false;

	[SerializeField]
	[Header("Reduce Raytrace Noise")]
	private bool m_EnableTAA = true;

	[SerializeField]
	private bool m_EnableReprojection = true;

	[SerializeField]
	private bool m_EnableFAA = true;

	[SerializeField]
	[Range(0.02f, 4f)]
	private float m_KernelSize = 0.5f;

	[SerializeField]
	[Range(0.1f, 1f)]
	private float m_StaticBlend = 0.5f;

	[SerializeField]
	[Range(0.1f, 1f)]
	private float m_DynamicBlend = 0.2f;

	public float quality => m_Quality;

	public int mipmapOffset => m_MipmapOffset;

	public int raySteps => m_RaySteps;

	public float stepLength => m_StepLength;

	public float reflectionIntensity => m_ReflectionIntensity;

	public float smothnessOverride => m_SmothnessOverride;

	public bool fastMode => m_FastMode;

	public bool enableTAA => m_EnableTAA;

	public bool enableReprojection => m_EnableReprojection;

	public bool enableFAA => m_EnableFAA;

	public float kernelSize => m_KernelSize;

	public float staticBlend => m_StaticBlend;

	public float dynamicBlend => m_DynamicBlend;
}
