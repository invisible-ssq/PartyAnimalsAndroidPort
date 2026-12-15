using UnityEngine;

public class MaterialSetLightCookie : MonoBehaviour
{
	private Matrix4x4 _lightMatrix;

	private Vector3 _lightDir;

	private float _Light_cookie_size;

	private Texture _Light_cookie_texture;

	private Light _light;

	private MovingSun _movingsun;

	private void Start()
	{
		_light = GetComponent<Light>();
		_movingsun = GetComponent<MovingSun>();
	}

	private void Update()
	{
		_lightDir = base.transform.forward;
		_lightMatrix = base.transform.worldToLocalMatrix;
		Shader.SetGlobalMatrix("_LightMatrix", _lightMatrix);
		Shader.SetGlobalFloat("_LightCookieSize", _light.cookieSize);
		Shader.SetGlobalTexture("_LightCookie", _light.cookie);
		Shader.SetGlobalVector("_LightWorldDir", _lightDir);
		Shader.SetGlobalVector("_OceanLightDir", -_lightDir);
		Shader.SetGlobalColor("_OceanLightColor0", (_light.color * _light.intensity).linear);
	}
}
