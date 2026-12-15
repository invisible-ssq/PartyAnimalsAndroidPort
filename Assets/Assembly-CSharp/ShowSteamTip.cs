using System.Collections;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShowSteamTip : MonoBehaviour
{
	private SpriteButton m_SpriteButton;

	private GameObject m_SteamTipGo;

	private float m_MouseHoverTimer;

	public string steamName { get; set; }

	private void Awake()
	{
		m_SpriteButton = GetComponent<SpriteButton>();
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse())
		{
			if (m_SpriteButton.isHovering)
			{
				m_MouseHoverTimer += Time.deltaTime;
				if (m_MouseHoverTimer > 1f && m_SteamTipGo == null)
				{
					StartCoroutine(ShowTip());
				}
			}
			else if (m_SteamTipGo != null)
			{
				HideTip();
				m_MouseHoverTimer = 0.05f;
			}
		}
		else if (m_SteamTipGo != null)
		{
			SbBehaviour componentInParent = GetComponentInParent<SbBehaviour>();
			if (componentInParent != null && EventSystem.current.currentSelectedGameObject != componentInParent.gameObject)
			{
				HideTip();
			}
		}
	}

	public IEnumerator ShowTip()
	{
		if (m_SteamTipGo != null || !base.gameObject.activeInHierarchy)
		{
			yield break;
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "friendui",
			assetName = "SteamTip"
		};
		m_SteamTipGo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		Text steamNameText = m_SteamTipGo.GetComponentInChildren<Text>();
		steamNameText.text = "Steam - " + steamName;
		yield return new WaitForEndOfFrame();
		if (!(m_SteamTipGo != null))
		{
			yield break;
		}
		RectTransform rectTrans = m_SteamTipGo.GetComponent<RectTransform>();
		if (!(base.transform != null))
		{
			yield break;
		}
		rectTrans.position = base.transform.position;
		if (!(steamNameText != null))
		{
			yield break;
		}
		Transform steamNameTextTransform = steamNameText.transform;
		if (steamNameTextTransform != null)
		{
			float textHalfWidth = steamNameTextTransform.parent.GetComponent<RectTransform>().rect.width / 2f * steamNameTextTransform.lossyScale.x;
			float excessiveLength = rectTrans.position.x + textHalfWidth - (float)Screen.width;
			if (excessiveLength > 0f)
			{
				m_SteamTipGo.transform.GetChild(0).position -= new Vector3(excessiveLength, 0f, 0f);
			}
		}
	}

	public void HideTip()
	{
		if (!(m_SteamTipGo == null))
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_SteamTipGo);
			m_SteamTipGo = null;
		}
	}

	public bool IsTipShowing()
	{
		return m_SteamTipGo != null;
	}
}
