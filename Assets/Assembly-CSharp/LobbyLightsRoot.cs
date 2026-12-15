using UnityEngine;

public class LobbyLightsRoot : MonoBehaviour, LobbyController.ICharacterCallbacks
{
	private LobbyController m_LobbyController;

	private void Start()
	{
		m_LobbyController = Object.FindObjectOfType<LobbyController>();
		if (m_LobbyController != null)
		{
			m_LobbyController.AddCharacterCallbacks(this);
		}
	}

	private void OnDestroy()
	{
		if (m_LobbyController != null)
		{
			m_LobbyController.RemoveCharacterCallback(this);
		}
	}

	void LobbyController.ICharacterCallbacks.OnCharacterPositionOn(int index)
	{
		if (base.transform.childCount <= index)
		{
			string text = "";
			text = ((index >= SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum()) ? (text + "LightOthers") : (text + "LightSelf"));
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("lobby", text, $"{text}-{index}", base.transform);
			gameObject.transform.position = HelperUtil.GetCharacterPos(index, SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum());
		}
		else
		{
			Transform child = base.transform.GetChild(index);
			child.gameObject.SetActive(value: true);
		}
	}

	void LobbyController.ICharacterCallbacks.OnCharacterPositionOff(int index)
	{
		if (index < base.transform.childCount)
		{
			Transform child = base.transform.GetChild(index);
			child.gameObject.SetActive(value: false);
		}
	}
}
