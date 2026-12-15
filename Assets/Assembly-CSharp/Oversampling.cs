using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class Oversampling : MonoBehaviour
{
	public Material blendMat;

	public Camera backgroundCamera;

	public Camera uiCamera;

	private Vector2 m_ScreenResolution;

	private void Start()
	{
		m_ScreenResolution = new Vector2(Screen.width, Screen.height);
		ChangeRTResolution();
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		blendMat.SetTexture("_MainTex", SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT);
		blendMat.SetTexture("_SecondaryTex", SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT);
		Graphics.Blit(null, destination, blendMat);
	}

	private void Update()
	{
		if (Math.Abs((float)Screen.width - m_ScreenResolution.x) > 0.1f || Math.Abs((float)Screen.height - m_ScreenResolution.y) > 0.1f)
		{
			m_ScreenResolution = new Vector2(Screen.width, Screen.height);
			ChangeRTResolution();
		}
	}

	private void ChangeRTResolution()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT != null && (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.width != Screen.width || SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.height != Screen.height))
		{
			Debug.LogFormat("[Oversampling] ChangeRTResolution Release uiRT, Screen.width:{0}, Screen.height:{1}", Screen.width, Screen.height);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.Release();
			RuntimeUtilities.Destroy(SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT = null;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT != null && (SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.width != Screen.width || SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.height != Screen.height))
		{
			Debug.LogFormat("[Oversampling] ChangeRTResolution Release backgroundRT");
			SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.Release();
			RuntimeUtilities.Destroy(SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT = null;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT == null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT = new RenderTexture(Screen.width, Screen.height, 24);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.format = RenderTextureFormat.ARGB32;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.useMipMap = true;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.filterMode = FilterMode.Trilinear;
			bool flag = SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.Create();
			int num = 1;
			while (!flag)
			{
				num *= 2;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT = new RenderTexture(Screen.width / num, Screen.height / num, 24);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.format = RenderTextureFormat.ARGB32;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.useMipMap = true;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.filterMode = FilterMode.Trilinear;
				flag = SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT.Create();
			}
			Debug.LogFormat("[Oversampling] ChangeRTResolution Create backgroundRT ratio:{0}", num);
		}
		backgroundCamera.targetTexture = SingletonMonoBehaviour<StaticGameInfo>.singleton.backgroundRT;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT == null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT = new RenderTexture(Screen.width, Screen.height, 24);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.format = RenderTextureFormat.ARGB32;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.useMipMap = true;
			SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.filterMode = FilterMode.Trilinear;
			bool flag2 = SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.Create();
			int num2 = 1;
			while (!flag2)
			{
				num2 *= 2;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT = new RenderTexture(Screen.width / num2, Screen.height / num2, 24);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.format = RenderTextureFormat.ARGB32;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.useMipMap = true;
				SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.filterMode = FilterMode.Trilinear;
				flag2 = SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT.Create();
			}
			Debug.LogFormat("[Oversampling] ChangeRTResolution Create uiRT ratio:{0}", num2);
		}
		uiCamera.targetTexture = SingletonMonoBehaviour<StaticGameInfo>.singleton.uiRT;
	}
}
