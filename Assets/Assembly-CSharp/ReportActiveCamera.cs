using UnityEngine;

public class ReportActiveCamera : MonoBehaviour
{
	private void OnEnable()
	{
		Camera component = GetComponent<Camera>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentBlurCamera = component;
	}
}
