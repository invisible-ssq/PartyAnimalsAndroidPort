using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Light))]
[ExecuteInEditMode]
public class NGSS_Local : MonoBehaviour
{
	public enum ShadowMapResolution
	{
		UseQualitySettings = 0x100,
		VeryLow = 0x200,
		Low = 0x400,
		Med = 0x800,
		High = 0x1000,
		Ultra = 0x2000
	}

	[Tooltip("Check this option to disable this component from receiving updates calls at runtime or when you hit play in Editor.\nUseful when you have lot of lights in your scene and you don't want that many update calls.")]
	public bool NGSS_DISABLE_ON_PLAY = false;

	[Tooltip("Check this option if you don't need to update shadows variables at runtime, only once when scene loads.\nUseful when you have lot of lights in your scene and you don't want that many update calls.")]
	public bool NGSS_NO_UPDATE_ON_PLAY = false;

	[Tooltip("If enabled, this component will manage GLOBAL SETTINGS for all Local shadows.\nEnable this option only in one of your scene local lights to avoid multiple lights fighting for global tweaks.\nLOCAL SETTINGS are not affected by this option.")]
	public bool NGSS_MANAGE_GLOBAL_SETTINGS = false;

	[Header("GLOBAL SETTINGS")]
	[Space]
	[Tooltip("Used to test blocker search and early bail out algorithms. Keep it as low as possible, might lead to noise artifacts if too low.\nRecommended values: Mobile = 8, Consoles & VR = 16, Desktop = 24")]
	[Range(4f, 32f)]
	public int NGSS_SAMPLING_TEST = 16;

	[Tooltip("Number of samplers per pixel used for PCF and PCSS shadows algorithms.\nRecommended values: Mobile = 12, Consoles & VR = 24, Desktop Med = 32, Desktop High = 48, Desktop Ultra = 64")]
	[Range(4f, 64f)]
	public int NGSS_SAMPLING_FILTER = 32;

	[Space]
	[Tooltip("If zero = 100% noise.\nIf one = 100% dithering.\nUseful when fighting banding.")]
	[Range(0f, 1f)]
	public int NGSS_NOISE_TO_DITHERING_SCALE = 0;

	[Tooltip("If you set the noise scale value to something less than 1 you need to input a noise texture.\nRecommended noise textures are blue noise signals.")]
	public Texture2D NGSS_NOISE_TEXTURE;

	[Space]
	[Tooltip("Number of samplers per pixel used for PCF and PCSS shadows algorithms.\nRecommended values: Mobile = 12, Consoles & VR = 24, Desktop Med = 32, Desktop High = 48, Desktop Ultra = 64")]
	[Range(0f, 1f)]
	public float NGSS_SHADOWS_OPACITY = 1f;

	[Space]
	public bool NGSS_FALLBACK_TO_INTERNAL = false;

	[Space]
	[Range(0f, 1f)]
	public float NGSS_INTERNAL_SHADOW_STRENGTH = 1f;

	[Header("LOCAL SETTINGS")]
	[Tooltip("PCSS Requires inline sampling and SM3.5.\nProvides Area Light soft-shadows.\nDisable it if you are looking for PCF filtering (uniform soft-shadows) which runs with SM3.0.")]
	public bool NGSS_PCSS_ENABLED = true;

	[Tooltip("How soft shadows are when close to caster. Low values means sharper shadows.")]
	[Range(0f, 2f)]
	public float NGSS_PCSS_SOFTNESS_NEAR = 0f;

	[Tooltip("How soft shadows are when far from caster. Low values means sharper shadows.")]
	[Range(0f, 2f)]
	public float NGSS_PCSS_SOFTNESS_FAR = 1f;

	[Tooltip("Value to fix blocker search bias artefacts. Be careful with extreme values, can lead to false self-shadowing.")]
	[Range(0f, 1f)]
	public float NGSS_PCSS_BLOCKER_BIAS = 0f;

	[Space]
	[Tooltip("Defines the Penumbra size of this shadows.")]
	[Range(0f, 1f)]
	public float NGSS_SHADOWS_SOFTNESS = 1f;

	[Tooltip("Shadows resolution.\nUseQualitySettings = From Quality Settings, SuperLow = 512, Low = 1024, Med = 2048, High = 4096, Ultra = 8192.")]
	public ShadowMapResolution NGSS_SHADOWS_RESOLUTION = ShadowMapResolution.UseQualitySettings;

	private bool isInitialized = false;

	private Light _LocalLight;

	private CommandBuffer m_LocalSettingCommandBuffer;

	public bool isSetup { get; set; }

	private Light LocalLight
	{
		get
		{
			if (_LocalLight == null)
			{
				_LocalLight = GetComponent<Light>();
			}
			return _LocalLight;
		}
	}

	private void OnDisable()
	{
		isInitialized = false;
		if (m_LocalSettingCommandBuffer != null)
		{
			if (LocalLight != null)
			{
				LocalLight.RemoveCommandBuffer(LightEvent.AfterShadowMap, m_LocalSettingCommandBuffer);
			}
			m_LocalSettingCommandBuffer = null;
		}
	}

	private void OnEnable()
	{
		if (IsNotSupported())
		{
			Debug.LogWarning("Unsupported graphics API, NGSS requires at least SM3.0 or higher and DX9 is not supported.", this);
			base.enabled = false;
			return;
		}
		if (m_LocalSettingCommandBuffer == null)
		{
			m_LocalSettingCommandBuffer = new CommandBuffer();
			m_LocalSettingCommandBuffer.name = "NGSS Local Settings";
			if (LocalLight != null)
			{
				LocalLight.AddCommandBuffer(LightEvent.AfterShadowMap, m_LocalSettingCommandBuffer);
			}
		}
		Init();
	}

	private void Init()
	{
		if (isInitialized || LocalLight.shadows == LightShadows.None)
		{
			return;
		}
		LocalLight.shadows = ((!NGSS_PCSS_ENABLED) ? LightShadows.Hard : LightShadows.Soft);
		if (NGSS_PCSS_ENABLED)
		{
			if (m_LocalSettingCommandBuffer != null)
			{
				m_LocalSettingCommandBuffer.Clear();
				m_LocalSettingCommandBuffer.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MIN", NGSS_PCSS_SOFTNESS_NEAR);
				m_LocalSettingCommandBuffer.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MAX", NGSS_PCSS_SOFTNESS_FAR);
			}
			else
			{
				Shader.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MIN", NGSS_PCSS_SOFTNESS_NEAR);
				Shader.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MAX", NGSS_PCSS_SOFTNESS_FAR);
			}
		}
		SetProperties(NGSS_MANAGE_GLOBAL_SETTINGS);
		if (NGSS_NOISE_TEXTURE == null)
		{
			NGSS_NOISE_TEXTURE = Resources.Load<Texture2D>("BlueNoise_R8_8");
		}
		Shader.SetGlobalTexture("_BlueNoiseTexture", NGSS_NOISE_TEXTURE);
		isInitialized = true;
		NGSS_NO_UPDATE_ON_PLAY = true;
	}

	private bool IsNotSupported()
	{
		return SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES2;
	}

	private void Update()
	{
		if (LocalLight.shadows == LightShadows.None || LocalLight.type == LightType.Directional)
		{
			return;
		}
		if (Application.isPlaying)
		{
			if (NGSS_DISABLE_ON_PLAY)
			{
				base.enabled = false;
				return;
			}
			if (NGSS_NO_UPDATE_ON_PLAY && isSetup)
			{
				return;
			}
		}
		SetProperties(NGSS_MANAGE_GLOBAL_SETTINGS);
		isSetup = true;
	}

	private void SetProperties(bool setLocalAndGlobalProperties)
	{
		if (NGSS_FALLBACK_TO_INTERNAL)
		{
			LocalLight.shadowStrength = NGSS_INTERNAL_SHADOW_STRENGTH;
		}
		else
		{
			LocalLight.shadowStrength = NGSS_SHADOWS_SOFTNESS;
		}
		if (NGSS_SHADOWS_RESOLUTION == ShadowMapResolution.UseQualitySettings)
		{
			if (QualitySettings.shadowResolution == ShadowResolution.Low)
			{
				LocalLight.shadowCustomResolution = 1024;
			}
			else if (QualitySettings.shadowResolution == ShadowResolution.Medium)
			{
				LocalLight.shadowCustomResolution = 2048;
			}
			else
			{
				LocalLight.shadowCustomResolution = 4096;
			}
		}
		else
		{
			LocalLight.shadowCustomResolution = (int)NGSS_SHADOWS_RESOLUTION;
		}
		if (!setLocalAndGlobalProperties)
		{
			return;
		}
		NGSS_SAMPLING_TEST = Mathf.Clamp(NGSS_SAMPLING_TEST, 4, NGSS_SAMPLING_FILTER);
		Shader.SetGlobalFloat("NGSS_TEST_SAMPLERS", NGSS_SAMPLING_TEST);
		Shader.SetGlobalFloat("NGSS_FALLBACK_TO_INTERNAL", NGSS_FALLBACK_TO_INTERNAL ? 1 : 0);
		LocalLight.shadows = ((!NGSS_PCSS_ENABLED) ? LightShadows.Hard : LightShadows.Soft);
		if (NGSS_PCSS_ENABLED)
		{
			if (m_LocalSettingCommandBuffer != null)
			{
				m_LocalSettingCommandBuffer.Clear();
				m_LocalSettingCommandBuffer.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MIN", NGSS_PCSS_SOFTNESS_NEAR);
				m_LocalSettingCommandBuffer.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MAX", NGSS_PCSS_SOFTNESS_FAR);
			}
			else
			{
				Shader.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MIN", NGSS_PCSS_SOFTNESS_NEAR);
				Shader.SetGlobalFloat("NGSS_PCSS_FILTER_LOCAL_MAX", NGSS_PCSS_SOFTNESS_FAR);
			}
		}
		Shader.SetGlobalFloat("NGSS_NOISE_TO_DITHERING_SCALE", NGSS_NOISE_TO_DITHERING_SCALE);
		Shader.SetGlobalFloat("NGSS_FILTER_SAMPLERS", NGSS_SAMPLING_FILTER);
		Shader.SetGlobalFloat("NGSS_GLOBAL_OPACITY", 1f - NGSS_SHADOWS_OPACITY);
	}
}
