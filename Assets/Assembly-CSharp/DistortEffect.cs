using UnityEngine;

[ExecuteInEditMode]
public class DistortEffect : MonoBehaviour
{
	public enum Quality
	{
		High,
		Medium,
		Low,
		Off
	}

	private Camera _camera;

	private Material _distortMaterial;

	private Material _blurMaterial;

	[SerializeField]
	private DistortCamera _distortCamera;

	[SerializeField]
	private LayerMask _distortLayers = -1;

	[SerializeField]
	private Quality _distortQuality = Quality.High;

	[SerializeField]
	private bool _distortFadeEnabled = true;

	[SerializeField]
	private float _distortFadeStart = 10f;

	[SerializeField]
	private float _distortFadeEnd = 100f;

	[SerializeField]
	private bool _blurEnabled = true;

	[SerializeField]
	private bool _blurUseSGX = false;

	[Range(0f, 2f)]
	[SerializeField]
	private int _blurDownsample = 1;

	[Range(0f, 10f)]
	[SerializeField]
	private float _blurSize = 3f;

	[Range(1f, 4f)]
	[SerializeField]
	private int _blurIterations = 2;

	private void CheckKeyword(string keyword, bool wantedState)
	{
		bool flag = Shader.IsKeywordEnabled(keyword);
		if (flag != wantedState)
		{
			if (wantedState)
			{
				Shader.EnableKeyword(keyword);
			}
			else
			{
				Shader.DisableKeyword(keyword);
			}
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!_camera)
		{
			_camera = GetComponent<Camera>();
			_camera.depthTextureMode |= DepthTextureMode.Depth;
		}
		if (!_distortCamera)
		{
			_distortCamera = GetComponentInChildren<DistortCamera>();
		}
		if ((bool)_camera && !_camera.orthographic && (bool)_distortCamera && _distortQuality != Quality.Off)
		{
			if (!_distortMaterial)
			{
				_distortMaterial = new Material(Shader.Find("Distort Fx/Image Effect"));
			}
			if (!_blurMaterial)
			{
				_blurMaterial = new Material(Shader.Find("Hidden/FastBlur"));
			}
			CheckKeyword("DISTORTFX_BLUR", _blurEnabled);
			CheckKeyword("DISTORTFX_DISTANCE_FADE", _distortFadeEnabled);
			Shader.SetGlobalFloat("_DistortFxFadeStart", _distortFadeStart);
			Shader.SetGlobalFloat("_DistortFxFadeEnd", _distortFadeEnd);
			_distortCamera.Render(_camera, _distortLayers, _distortQuality);
			_distortMaterial.SetTexture("_DistortTex", _distortCamera.targetCamera.targetTexture);
			RenderTexture renderTexture = null;
			if (_blurEnabled)
			{
				_distortMaterial.SetTexture("_MainTexBlur", renderTexture = Blur2(source));
			}
			Graphics.Blit(source, destination, _distortMaterial);
			if (renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
			}
		}
		else
		{
			Graphics.Blit(source, destination);
		}
	}

	private RenderTexture Blur2(RenderTexture source)
	{
		float num = 1f / (1f * (float)(1 << _blurDownsample));
		_blurMaterial.SetVector("_Parameter", new Vector4(_blurSize * num, (0f - _blurSize) * num, 0f, 0f));
		source.filterMode = FilterMode.Bilinear;
		int width = source.width >> _blurDownsample;
		int height = source.height >> _blurDownsample;
		RenderTexture a = RenderTexture.GetTemporary(width, height, 0, source.format);
		a.filterMode = FilterMode.Bilinear;
		RenderTexture b = RenderTexture.GetTemporary(width, height, 0, source.format);
		b.filterMode = FilterMode.Bilinear;
		Graphics.Blit(source, a, _blurMaterial, 0);
		for (int i = 0; i < _blurIterations; i++)
		{
			_blurMaterial.SetVector("_Parameter", new Vector4(_blurSize * num + (float)i, (0f - _blurSize) * num - (float)i, 0f, 0f));
			Graphics.Blit(a, b, _blurMaterial, (!_blurUseSGX) ? 1 : 3);
			Switch(ref a, ref b);
			Graphics.Blit(a, b, _blurMaterial, _blurUseSGX ? 4 : 2);
			Switch(ref a, ref b);
		}
		RenderTexture.ReleaseTemporary(b);
		return a;
	}

	private static void Switch(ref RenderTexture a, ref RenderTexture b)
	{
		RenderTexture renderTexture = a;
		a = b;
		b = renderTexture;
	}
}
