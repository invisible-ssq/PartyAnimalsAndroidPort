using SystemConfig;
using Network;
using TMPro;
using UnityEngine;

namespace Ui;

public class FpsPingCanvas : MonoBehaviour
{
	private const string kZeroPingStr = "0";

	public GameObject fpsGo;

	public GameObject pingGo;

	public TextMeshProUGUI fpsTextMeshProUGUI;

	public TextMeshProUGUI pingTextMeshProUGUI;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if ((SingletonMonoBehaviour<MainCanvas>.singleton != null && SingletonMonoBehaviour<MainCanvas>.singleton.showCharacterList) || (AutoCreateSingleton<DisplayConfig>.singleton.showMainUi && AutoCreateSingleton<DisplayConfig>.singleton.showFps))
		{
			fpsGo.SetActive(value: true);
		}
		else
		{
			fpsGo.SetActive(value: false);
		}
		if ((SingletonMonoBehaviour<MainCanvas>.singleton != null && SingletonMonoBehaviour<MainCanvas>.singleton.showCharacterList) || (AutoCreateSingleton<DisplayConfig>.singleton.showMainUi && AutoCreateSingleton<DisplayConfig>.singleton.showPing))
		{
			pingGo.SetActive(value: true);
		}
		else
		{
			pingGo.SetActive(value: false);
		}
		if (fpsGo.activeSelf)
		{
			fpsTextMeshProUGUI.text = (1f / Time.smoothDeltaTime).ToString("00");
		}
		if (pingGo.activeSelf)
		{
			if (BoltNetwork.isClient && ClientManager.currentConnection != null)
			{
				pingTextMeshProUGUI.text = (ClientManager.currentConnection.PingNetwork * 1000f).ToString("00");
			}
			else
			{
				pingTextMeshProUGUI.text = "0";
			}
		}
	}
}
