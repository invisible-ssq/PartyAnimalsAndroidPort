using Boxophobic;
using UnityEngine;

public class ADSGlobalSettings : MonoBehaviour
{
	public enum UpdateMode
	{
		Off,
		On
	}

	public enum GlobalSettingEnum
	{
		Simple,
		Seasons
	}

	[BCategory("Update")]
	public int category_Update;

	public UpdateMode realtimeUpdate = UpdateMode.Off;

	[BCategory("Globals")]
	public int category_Globals;

	public Texture2D globalTexture;

	public Vector4 globalSizeCenter = new Vector4(1f, 1f, 0f, 0f);

	[Space(10f)]
	public GlobalSettingEnum globalSettings = GlobalSettingEnum.Simple;

	[BCategory("Globals Simple")]
	public int category_Simple;

	[BInteractive(1)]
	public int InteractiveGlobalsSimple;

	[Range(0f, 8f)]
	public float globalTintIntensity = 1f;

	public Color globalTintColorOne = Color.white;

	public Color globalTintColorTwo = Color.white;

	[Range(0f, 1f)]
	public float globalLeavesAmount = 1f;

	[Range(0f, 1f)]
	public float globalLeavesVar = 0f;

	[Range(0f, 1f)]
	public float globalSizeMin = 1f;

	[Range(0f, 1f)]
	public float globalSizeMax = 1f;

	[BCategory("Globals Seasons (Experimental)")]
	public int category_Seasons;

	[BInteractive(1)]
	public int InteractiveGlobalsSeasons;

	[BRangeOptions(0f, 4f, new string[] { "Winter", "Spring", "Summer", "Autumn", "Winter" })]
	public float season = 2f;

	[Space(10f)]
	[Range(0f, 8f)]
	public float winterTintIntensity = 1f;

	public Color winterTintColorOne = Color.white;

	public Color winterTintColorTwo = Color.white;

	[Range(0f, 1f)]
	public float winterLeavesAmount = 1f;

	[Range(0f, 1f)]
	public float winterLeavesVar = 0f;

	[Range(0f, 1f)]
	public float winterSizeMin = 1f;

	[Range(0f, 1f)]
	public float winterSizeMax = 1f;

	[Space(10f)]
	[Range(0f, 8f)]
	public float springTintIntensity = 1f;

	public Color springTintColorOne = Color.white;

	public Color springTintColorTwo = Color.white;

	[Range(0f, 1f)]
	public float springLeavesAmount = 1f;

	[Range(0f, 1f)]
	public float springLeavesVar = 0f;

	[Range(0f, 1f)]
	public float springSizeMin = 1f;

	[Range(0f, 1f)]
	public float springSizeMax = 1f;

	[Space(10f)]
	[Range(0f, 8f)]
	public float summerTintIntensity = 1f;

	public Color summerTintColorOne = Color.white;

	public Color summerTintColorTwo = Color.white;

	[Range(0f, 1f)]
	public float summerLeavesAmount = 1f;

	[Range(0f, 1f)]
	public float summerLeavesVar = 0f;

	[Range(0f, 1f)]
	public float summerSizeMin = 1f;

	[Range(0f, 1f)]
	public float summerSizeMax = 1f;

	[Space(10f)]
	[Range(0f, 8f)]
	public float autumnTintIntensity = 1f;

	public Color autumnTintColorOne = Color.white;

	public Color autumnTintColorTwo = Color.white;

	[Range(0f, 1f)]
	public float autumnLeavesAmount = 1f;

	[Range(0f, 1f)]
	public float autumnLeavesVar = 0f;

	[Range(0f, 1f)]
	public float autumnSizeMin = 1f;

	[Range(0f, 1f)]
	public float autumnSizeMax = 1f;

	private void Start()
	{
		base.gameObject.name = "ADS Global Settings";
		SetGlobalShaderProperties();
	}

	private void Update()
	{
		Shader.SetGlobalFloat("ADS_GlobalTime", Time.time);
		if (realtimeUpdate != 0)
		{
			SetGlobalShaderProperties();
		}
	}

	private void SetGlobalShaderProperties()
	{
		if (globalTexture == null)
		{
			Shader.SetGlobalFloat("ADS_GlobalTex_ON", 0f);
		}
		else
		{
			Shader.SetGlobalFloat("ADS_GlobalTex_ON", 1f);
			if (globalTexture == null)
			{
				Shader.SetGlobalTexture("ADS_GlobalTex", Texture2D.whiteTexture);
			}
			else
			{
				Shader.SetGlobalTexture("ADS_GlobalTex", globalTexture);
			}
			float x = 1f / globalSizeCenter.x;
			float y = 1f / globalSizeCenter.y;
			float z = 1f / globalSizeCenter.x * globalSizeCenter.z - 0.5f;
			float w = 1f / globalSizeCenter.y * globalSizeCenter.w - 0.5f;
			Shader.SetGlobalVector("ADS_GlobalUVs", new Vector4(x, y, z, w));
		}
		if (globalSettings == GlobalSettingEnum.Simple)
		{
			InteractiveGlobalsSimple = 1;
			InteractiveGlobalsSeasons = 0;
			Shader.SetGlobalFloat("ADS_GlobalTintIntensity", globalTintIntensity);
			Shader.SetGlobalColor("ADS_GlobalTintColorOne", globalTintColorOne);
			Shader.SetGlobalColor("ADS_GlobalTintColorTwo", globalTintColorTwo);
			Shader.SetGlobalFloat("ADS_GlobalLeavesAmount", globalLeavesAmount);
			Shader.SetGlobalFloat("ADS_GlobalLeavesVar", globalLeavesVar);
			Shader.SetGlobalFloat("ADS_GlobalSizeMin", globalSizeMin - 1f);
			Shader.SetGlobalFloat("ADS_GlobalSizeMax", globalSizeMax - 1f);
			return;
		}
		InteractiveGlobalsSimple = 0;
		InteractiveGlobalsSeasons = 1;
		if (season < 0.15f)
		{
			season = 0f;
		}
		else if (season > 0.85f && season < 1.15f)
		{
			season = 1f;
		}
		else if (season > 1.85f && season < 2.15f)
		{
			season = 2f;
		}
		else if (season > 2.85f && season < 3.15f)
		{
			season = 3f;
		}
		else if (season > 3.85f)
		{
			season = 4f;
		}
		float num = 0f;
		if (season >= 0f && season < 1f)
		{
			num = season;
			Shader.SetGlobalFloat("ADS_GlobalTintIntensity", Mathf.Lerp(winterTintIntensity, springTintIntensity, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorOne", Color.Lerp(winterTintColorOne, springTintColorOne, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorTwo", Color.Lerp(winterTintColorTwo, springTintColorTwo, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesAmount", Mathf.Lerp(winterLeavesAmount, springLeavesAmount, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesVar", Mathf.Lerp(winterLeavesVar, springLeavesVar, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMin", Mathf.Lerp(winterSizeMin - 1f, springSizeMin - 1f, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMax", Mathf.Lerp(winterSizeMax - 1f, springSizeMax - 1f, num));
		}
		else if (season >= 1f && season < 2f)
		{
			num = season - 1f;
			Shader.SetGlobalFloat("ADS_GlobalTintIntensity", Mathf.Lerp(springTintIntensity, summerTintIntensity, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorOne", Color.Lerp(springTintColorOne, summerTintColorOne, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorTwo", Color.Lerp(springTintColorTwo, summerTintColorTwo, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesAmount", Mathf.Lerp(springLeavesAmount, summerLeavesAmount, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesVar", Mathf.Lerp(springLeavesVar, summerLeavesVar, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMin", Mathf.Lerp(springSizeMin - 1f, summerSizeMin - 1f, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMax", Mathf.Lerp(springSizeMax - 1f, summerSizeMax - 1f, num));
		}
		else if (season >= 2f && season < 3f)
		{
			num = season - 2f;
			Shader.SetGlobalFloat("ADS_GlobalTintIntensity", Mathf.Lerp(summerTintIntensity, autumnTintIntensity, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorOne", Color.Lerp(summerTintColorOne, autumnTintColorOne, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorTwo", Color.Lerp(summerTintColorTwo, autumnTintColorTwo, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesAmount", Mathf.Lerp(summerLeavesAmount, autumnLeavesAmount, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesVar", Mathf.Lerp(summerLeavesVar, autumnLeavesVar, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMin", Mathf.Lerp(summerSizeMin - 1f, autumnSizeMin - 1f, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMax", Mathf.Lerp(summerSizeMax - 1f, autumnSizeMax - 1f, num));
		}
		else if (season >= 3f && season <= 4f)
		{
			num = season - 3f;
			Shader.SetGlobalFloat("ADS_GlobalTintIntensity", Mathf.Lerp(autumnTintIntensity, winterTintIntensity, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorOne", Color.Lerp(autumnTintColorOne, winterTintColorOne, num));
			Shader.SetGlobalColor("ADS_GlobalTintColorTwo", Color.Lerp(autumnTintColorTwo, winterTintColorTwo, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesAmount", Mathf.Lerp(autumnLeavesAmount, winterLeavesAmount, num));
			Shader.SetGlobalFloat("ADS_GlobalLeavesVar", Mathf.Lerp(autumnLeavesVar, winterLeavesVar, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMin", Mathf.Lerp(autumnSizeMin - 1f, winterSizeMin - 1f, num));
			Shader.SetGlobalFloat("ADS_GlobalSizeMax", Mathf.Lerp(autumnSizeMax - 1f, winterSizeMax - 1f, num));
		}
	}
}
