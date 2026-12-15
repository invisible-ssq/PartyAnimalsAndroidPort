using System;
using System.Collections;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class EnterRoomTip : WindowUiBase
{
	public Text text;

	public SpriteButton closeButton;

	private bool m_AllowClose;

	private Localize m_TextLocalize;

	private StaticGameInfo.EnterRoomType m_EnterRoomType;

	public OnlineMenu onlineMenu { get; set; }

	public bool allowClose
	{
		get
		{
			return m_AllowClose;
		}
		set
		{
			m_AllowClose = value;
			closeButton.gameObject.SetActive(m_AllowClose);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		m_TextLocalize = text.GetComponent<Localize>();
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		if (allowClose)
		{
			onlineMenu.StopQuickJoin();
			StartCoroutine(DestroyEnterRoomTipDelay());
		}
	}

	private IEnumerator DestroyEnterRoomTipDelay()
	{
		yield return new WaitUntil(() => !onlineMenu.isConnectingRoom);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
	}

	public void SetText(StaticGameInfo.EnterRoomType enterRoomType)
	{
		m_EnterRoomType = enterRoomType;
		switch (enterRoomType)
		{
		case StaticGameInfo.EnterRoomType.JOINING:
			m_TextLocalize.SetTerm("MessageBox/Joining");
			break;
		case StaticGameInfo.EnterRoomType.CREATING:
			m_TextLocalize.SetTerm("MessageBox/Creating");
			break;
		case StaticGameInfo.EnterRoomType.MATCHING:
			m_TextLocalize.SetTerm("MessageBox/Matching");
			break;
		}
	}

	public StaticGameInfo.EnterRoomType GetCurrentEnterRoomType()
	{
		return m_EnterRoomType;
	}
}
