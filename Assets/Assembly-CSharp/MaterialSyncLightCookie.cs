using UnityEngine;

public class MaterialSyncLightCookie : MonoBehaviour
{
	private Light _light;

	private Matrix4x4 _lightMatrix;

	private float _Light_cookie_size;

	private Texture _Light_cookie_texture;

	private void Start()
	{
		_light = GetComponent<Light>();
	}

	private void Update()
	{
		_lightMatrix = base.transform.worldToLocalMatrix;
		Shader.SetGlobalMatrix("_LightMatrix", _lightMatrix);
		Shader.SetGlobalFloat("_LightCookieSize", _light.cookieSize);
		Shader.SetGlobalTexture("_LightCookie", _light.cookie);
		Shader.SetGlobalVector("_LightVec", _light.transform.forward);
	}
}
