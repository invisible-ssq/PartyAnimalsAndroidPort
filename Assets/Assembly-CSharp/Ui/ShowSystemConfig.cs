using UnityEngine;

namespace Ui;

public class ShowSystemConfig : SbBehaviour
{
	private MainMenuButton3D m_CustomGameMenu3D;

	protected override void Awake()
	{
		base.Awake();
		m_CustomGameMenu3D = GetComponent<MainMenuButton3D>();
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		Debug.LogFormat("[ShowSystemConfig] OnButtonClicked");
		if (!m_CustomGameMenu3D.isInInterval)
		{
			m_CustomGameMenu3D.isInInterval = true;
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(m_CustomGameMenu3D.ButtonClickInterval());
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowOptions();
		}
	}
}
