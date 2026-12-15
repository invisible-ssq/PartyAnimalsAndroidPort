using UnityEngine;

namespace XFurStudio;

[ExecuteInEditMode]
public class XFur_WeatherSystem : MonoBehaviour
{
	public bool wind;

	public bool snow;

	public bool rain;

	public Vector3 windDir = Vector3.forward;

	public float windIntensity = 0.2f;

	public float windTurbulence = 0.65f;

	public float snowIntensity;

	public float rainIntensity;

	public static Vector3 snowDirection;

	public static Vector3 rainDirection;

	public static float snowStrength;

	public static float rainStrength;

	public void Update()
	{
		windDir = base.transform.forward;
		rainDirection = Vector3.Lerp(Vector3.down, windDir, windIntensity);
		rainStrength = (rain ? rainIntensity : 0f);
		snowDirection = Vector3.Lerp(Vector3.down, windDir, windIntensity / 2f);
		snowStrength = (snow ? snowIntensity : 0f);
		Shader.SetGlobalFloat("_WindSpeed", windTurbulence);
		Shader.SetGlobalVector("_WindDirection", windDir * windIntensity);
	}

	private void OnDrawGizmos()
	{
	}
}
