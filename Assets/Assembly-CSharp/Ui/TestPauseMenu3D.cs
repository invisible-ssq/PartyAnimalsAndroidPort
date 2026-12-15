using UnityEngine;

namespace Ui;

public class TestPauseMenu3D : MonoBehaviour
{
	public GameObject prefab;

	private PauseMenu3D m_PauseMenu3D;

	private void Update()
	{
		if ((KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.T))
		{
			if (m_PauseMenu3D == null)
			{
				GameObject gameObject = Object.Instantiate(prefab);
				m_PauseMenu3D = gameObject.GetComponent<PauseMenu3D>();
			}
			else
			{
				m_PauseMenu3D.SlideOutAndDestroy();
			}
		}
	}
}
