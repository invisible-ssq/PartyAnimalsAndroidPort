using Boxophobic;
using UnityEngine;

public class ADSGlobalMotion : MonoBehaviour
{
	public enum UpdateMode
	{
		Off,
		On
	}

	[BCategory("Update")]
	public int category_Update;

	public UpdateMode realtimeUpdate = UpdateMode.Off;

	[BMessage("Warning", "Please note that Motion Speed, Turbulence Speed and Turbulence Scale won't work properly with contiunous realtime update!", 5f, 0f)]
	public bool message_Update;

	[BCategory("Motion")]
	public int category_Motion;

	public float motionAmplitude = 1f;

	public float motionSpeed = 1f;

	public float motionScale = 1f;

	[BCategory("Turbulence")]
	public int category_Turbulence;

	public Texture2D turbulenceTexture;

	public float turbulenceContrast = 1f;

	public float turbulenceSpeed = 1f;

	public float turbulenceScale = 1f;

	private void Start()
	{
		base.gameObject.name = "ADS Global Motion";
		if (Application.isPlaying)
		{
			base.gameObject.GetComponent<MeshRenderer>().enabled = false;
		}
		else
		{
			base.gameObject.GetComponent<MeshRenderer>().enabled = true;
		}
		SetGlobalShaderProperties();
	}

	private void Update()
	{
		if (realtimeUpdate != 0)
		{
			SetGlobalShaderProperties();
		}
	}

	private void SetGlobalShaderProperties()
	{
		Shader.SetGlobalVector("ADS_GlobalDirection", base.gameObject.transform.forward);
		Shader.SetGlobalFloat("ADS_GlobalAmplitude", motionAmplitude);
		Shader.SetGlobalFloat("ADS_GlobalSpeed", motionSpeed);
		Shader.SetGlobalFloat("ADS_GlobalScale", motionScale);
		if (turbulenceTexture == null || turbulenceContrast <= 0f)
		{
			Shader.SetGlobalFloat("ADS_TurbulenceTex_ON", 0f);
			return;
		}
		Shader.SetGlobalFloat("ADS_TurbulenceTex_ON", 1f);
		if (turbulenceTexture == null)
		{
			Shader.SetGlobalTexture("ADS_TurbulenceTex", Texture2D.whiteTexture);
		}
		else
		{
			Shader.SetGlobalTexture("ADS_TurbulenceTex", turbulenceTexture);
		}
		Shader.SetGlobalFloat("ADS_TurbulenceContrast", turbulenceContrast);
		Shader.SetGlobalFloat("ADS_TurbulenceSpeed", turbulenceSpeed * 0.1f);
		Shader.SetGlobalFloat("ADS_TurbulenceScale", turbulenceScale * 0.1f);
	}
}
