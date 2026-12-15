using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class DistortCamera : MonoBehaviour
{
	[SerializeField]
	private Camera _targetCamera;

	private Shader _shader;

	private DistortEffect.Quality _quality;

	public Camera targetCamera => _targetCamera;

	public int Width => _quality switch
	{
		DistortEffect.Quality.Medium => Screen.width / 2, 
		DistortEffect.Quality.Low => Screen.width / 4, 
		_ => Screen.width, 
	};

	public int Height => _quality switch
	{
		DistortEffect.Quality.Medium => Screen.height / 2, 
		DistortEffect.Quality.Low => Screen.height / 4, 
		_ => Screen.height, 
	};

	protected void Start()
	{
		_targetCamera.enabled = false;
	}

	private IEnumerator ReleaseRenderTexture(RenderTexture rt)
	{
		yield return null;
		yield return null;
		if ((bool)rt)
		{
			rt.Release();
		}
	}

	private void CreateRenderTexture()
	{
		_targetCamera.targetTexture = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGBFloat);
		_targetCamera.targetTexture.name = "Distort Volumes Texture";
	}

	private void EnsureRenderTexture()
	{
		if ((bool)_targetCamera.targetTexture)
		{
			RenderTexture targetTexture = _targetCamera.targetTexture;
			if (targetTexture.width != Width || targetTexture.height != Height)
			{
				ReleaseRenderTexture(targetTexture);
				_targetCamera.targetTexture = null;
				CreateRenderTexture();
			}
		}
		else
		{
			CreateRenderTexture();
		}
	}

	public void Render(Camera mainCamera, LayerMask layerMask, DistortEffect.Quality quality)
	{
		_quality = quality;
		EnsureRenderTexture();
		_targetCamera.allowHDR = false;
		_targetCamera.allowMSAA = false;
		_targetCamera.orthographic = false;
		_targetCamera.useOcclusionCulling = false;
		_targetCamera.cullingMask = layerMask;
		_targetCamera.renderingPath = RenderingPath.Forward;
		_targetCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
		_targetCamera.clearFlags = CameraClearFlags.Color;
		_targetCamera.fieldOfView = mainCamera.fieldOfView;
		_targetCamera.farClipPlane = mainCamera.farClipPlane;
		_targetCamera.nearClipPlane = mainCamera.nearClipPlane;
		if (!_shader)
		{
			_shader = Shader.Find("Hidden/Distort Fx/Replacement");
		}
		_targetCamera.SetReplacementShader(_shader, "Distort");
		_targetCamera.Render();
	}
}
