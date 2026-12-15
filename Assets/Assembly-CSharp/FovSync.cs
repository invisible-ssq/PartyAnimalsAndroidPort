using UnityEngine;

public class FovSync : MonoBehaviour
{
	private Camera depthCamera;

	private Camera mainCam;

	private void Start()
	{
		depthCamera = GetComponent<Camera>();
		mainCam = base.transform.parent.GetComponent<Camera>();
	}

	private void Update()
	{
		if (depthCamera.fieldOfView != mainCam.fieldOfView)
		{
			depthCamera.fieldOfView = mainCam.fieldOfView;
		}
		if (depthCamera.nearClipPlane != mainCam.nearClipPlane)
		{
			depthCamera.nearClipPlane = mainCam.nearClipPlane;
		}
		if (depthCamera.farClipPlane != mainCam.farClipPlane)
		{
			depthCamera.farClipPlane = mainCam.farClipPlane;
		}
	}
}
