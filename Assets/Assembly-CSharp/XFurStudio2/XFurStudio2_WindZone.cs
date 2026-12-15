using UnityEngine;

namespace XFurStudio2;

[ExecuteAlways]
public class XFurStudio2_WindZone : MonoBehaviour
{
	[Range(0f, 32f)]
	public float WindFrequency = 8f;

	[Range(0f, 2f)]
	public float WindStrength = 0.3f;

	[Range(0f, 1f)]
	public float SnowIntensity = 0f;

	[Range(0f, 1f)]
	public float RainIntensity = 0f;

	[Range(0f, 1f)]
	public float SnowWindInfluence = 0f;

	[Range(0f, 1f)]
	public float RainWindInfluence = 0f;

	public Vector3 SnowDirection = Vector3.down;

	public Vector3 RainDirection = Vector3.down;

	public Vector3 SnowAbsDirection = Vector3.down;

	public Vector3 RainAbsDirection = Vector3.down;

	public string Version => "2.0";

	public void Start()
	{
	}

	public void Update()
	{
		Shader.SetGlobalVector("_XFurWindDirectionFreq", new Vector4(base.transform.forward.x, base.transform.forward.y, base.transform.forward.z, WindFrequency));
		Shader.SetGlobalFloat("_XFurWindStrength", WindStrength);
		SnowDirection = (SnowAbsDirection + base.transform.forward * WindStrength * SnowWindInfluence).normalized;
		RainDirection = (RainAbsDirection + base.transform.forward * WindStrength * RainWindInfluence).normalized;
	}
}
