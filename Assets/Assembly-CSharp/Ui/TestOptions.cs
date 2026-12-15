using UnityEngine;

namespace Ui;

public class TestOptions : MonoBehaviour
{
	public GameObject canvasPrefab;

	public GameObject optionsUiPrefab;

	private GameObject m_CanvasGo;

	private GameObject m_OptionsInstance;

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
		if (m_OptionsInstance == null)
		{
			m_OptionsInstance = Object.Instantiate(optionsUiPrefab, m_CanvasGo.transform);
			AutoNavigatePanel component = m_OptionsInstance.GetComponent<AutoNavigatePanel>();
			if (component != null)
			{
				Object.Destroy(component);
			}
		}
		else
		{
			Object.Destroy(m_OptionsInstance);
		}
	}
}
