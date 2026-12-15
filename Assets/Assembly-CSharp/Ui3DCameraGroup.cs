using Ui;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class Ui3DCameraGroup : MonoBehaviour
{
	public Camera mainCamera;

	public Camera uiCamera;

	public PostProcessLayer uiPostProcessLayer;

	private void Awake()
	{
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null)
		{
			SingletonMonoBehaviour<MenuUiRoot>.singleton.ui3DCameraGroup = this;
		}
	}
}
