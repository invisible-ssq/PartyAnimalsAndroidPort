using UnityEngine;

namespace Ui;

public class TestLoadingScene : MonoBehaviour
{
	public GameObject canvasPrefab;

	public GameObject loadingSceneUiPrefab;

	public string mapName;

	private GameObject m_CanvasGo;

	private LoadingSceneUiRoot m_LoadingSceneUiRoot;

	private void Update()
	{
		if ((!KMInput.GetKey(KeyCode.LeftControl) && !KMInput.GetKey(KeyCode.RightControl)) || !KMInput.GetKeyDown(KeyCode.T))
		{
			return;
		}
		if (m_CanvasGo == null)
		{
			m_CanvasGo = Object.Instantiate(canvasPrefab);
		}
		if (m_LoadingSceneUiRoot == null)
		{
			GameObject gameObject = Object.Instantiate(loadingSceneUiPrefab, m_CanvasGo.transform);
			m_LoadingSceneUiRoot = gameObject.GetComponent<LoadingSceneUiRoot>();
			m_LoadingSceneUiRoot.mapName = mapName;
			m_LoadingSceneUiRoot.canvasSize = m_CanvasGo.GetComponent<RectTransform>().sizeDelta;
			AutoNavigatePanel component = gameObject.GetComponent<AutoNavigatePanel>();
			if (component != null)
			{
				Object.Destroy(component);
			}
		}
		else
		{
			m_LoadingSceneUiRoot.SlideOutAndDestroy();
		}
	}
}
