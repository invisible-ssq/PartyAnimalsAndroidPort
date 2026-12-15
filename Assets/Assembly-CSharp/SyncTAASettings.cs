using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class SyncTAASettings : MonoBehaviour
{
	public PostProcessLayer MainCameraPPL;

	private PostProcessLayer myPPL;

	private void Awake()
	{
		myPPL = GetComponent<PostProcessLayer>();
	}

	private void Update()
	{
		PostProcessLayer.Antialiasing antialiasingMode = MainCameraPPL.antialiasingMode;
		if (antialiasingMode == PostProcessLayer.Antialiasing.TemporalAntialiasing)
		{
			myPPL.antialiasingMode = PostProcessLayer.Antialiasing.TemporalAntialiasing;
			MainCameraPPL.temporalAntialiasing.stationaryBlending = 0f;
			MainCameraPPL.temporalAntialiasing.motionBlending = 0f;
			MainCameraPPL.temporalAntialiasing.sharpness = 0f;
			myPPL.temporalAntialiasing.jitterSpread = MainCameraPPL.temporalAntialiasing.jitterSpread;
			myPPL.volumeLayer = 0;
		}
	}
}
