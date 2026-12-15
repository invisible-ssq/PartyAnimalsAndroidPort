using UnityEngine;

public class AutoUpdateLightProbeProxy : MonoBehaviour
{
	private LightProbeProxyVolume _lightProbeProxyVolume;

	private void Start()
	{
		_lightProbeProxyVolume = GetComponent<LightProbeProxyVolume>();
	}

	private void OnBecameVisible()
	{
		_lightProbeProxyVolume.Update();
	}
}
