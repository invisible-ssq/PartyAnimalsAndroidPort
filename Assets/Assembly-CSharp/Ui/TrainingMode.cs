using System.Collections;
using UnityEngine;

namespace Ui;

public class TrainingMode : SbBehaviour
{
	private MainMenuButton3D m_CustomGameMenu3D;

	protected override void Awake()
	{
		base.Awake();
		m_CustomGameMenu3D = GetComponent<MainMenuButton3D>();
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		Debug.LogFormat("[TrainingMode] OnButtonClicked");
		if (!m_CustomGameMenu3D.isInInterval)
		{
			m_CustomGameMenu3D.isInInterval = true;
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(m_CustomGameMenu3D.ButtonClickInterval());
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(StartTutorialDelay());
		}
	}

	private IEnumerator StartTutorialDelay()
	{
		yield return new WaitForSeconds(SingletonMonoBehaviour<MenuUiRoot>.singleton.menuAnimationDelay);
		string tutorialSceneName = "000_Tutorial";
		SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(tutorialSceneName);
		SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName = tutorialSceneName;
		SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
		{
			StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevelAsync("scene", "000_Tutorial", isAdditive: false));
		});
	}
}
