using Replay;
using UnityEngine;

namespace Ui;

public class MainCanvasReplayHelper : MonoBehaviour
{
	private bool m_IsLastUpdateInReplaying;

	private GameObject m_ReplaySpeedDisplay;

	private MainCanvas m_MainCanvas;

	private void Start()
	{
		m_MainCanvas = GetComponent<MainCanvas>();
	}

	private void Update()
	{
		if ((SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay() || SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode) && SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			m_IsLastUpdateInReplaying = SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying;
		}
	}

	private void CreateSpeedDisplay()
	{
		if (m_ReplaySpeedDisplay == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "ReplaySpeedDisplay";
			createUiItemTask.parentTransform = m_MainCanvas.inGameUiRootRectTransform;
			m_ReplaySpeedDisplay = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
	}

	private void DestroySpeedDisplay()
	{
		if (m_ReplaySpeedDisplay != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_ReplaySpeedDisplay);
			m_ReplaySpeedDisplay = null;
		}
	}
}
