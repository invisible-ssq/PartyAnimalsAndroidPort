using I2.Loc;
using Network.Account;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class FriendItemBase : SbBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public AutoStrText accountNameText;

	public Text stateText;

	public Image icon;

	public ShowSteamTip steamTipIcon;

	private Color m_IconNormal = Color.white;

	private Color m_IconDisable = new Color(1f, 1f, 1f, 0.7058824f);

	private Color m_StateOnlineColor = new Color(32f / 85f, 0.8235294f, 0.043137256f, 1f);

	private Color m_StateOfflineColor = new Color(0.7490196f, 0.77254903f, 69f / 85f, 1f);

	private Color m_StateCanJoinColor = new Color(32f / 85f, 0.8235294f, 0.043137256f, 1f);

	private Color m_AccountNameOnlineColor = new Color(4f / 15f, 0.2901961f, 0.34509805f, 1f);

	private Color m_AccountNameOfflineColor = new Color(4f / 15f, 0.2901961f, 0.34509805f, 0.5882353f);

	private bool m_AxisSelected;

	private float m_SelectedTime = 0f;

	private const float kShowSteamNameTipTime = 1f;

	private Localize m_StatusLocalize;

	public FriendInfo friendInfo { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		m_StatusLocalize = stateText.GetComponent<Localize>();
	}

	private void Update()
	{
		if (m_AxisSelected && Time.time - m_SelectedTime > 1f)
		{
			StartCoroutine(steamTipIcon.ShowTip());
			m_AxisSelected = false;
		}
	}

	private void LateUpdate()
	{
		if (steamTipIcon.IsTipShowing() && !m_SpriteButton.IsInteractable() && EventSystem.current.currentSelectedGameObject == base.gameObject)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	void ISelectHandler.OnSelect(BaseEventData eventData)
	{
		if (eventData is AxisEventData)
		{
			m_AxisSelected = true;
			m_SelectedTime = Time.time;
		}
	}

	void IDeselectHandler.OnDeselect(BaseEventData eventData)
	{
		steamTipIcon.HideTip();
		m_AxisSelected = false;
	}

	private void OnDestroy()
	{
		steamTipIcon.HideTip();
	}

	public virtual void SetFriendInfo(FriendInfo friendInfo)
	{
		this.friendInfo = friendInfo;
		steamTipIcon.steamName = friendInfo.steamName;
		accountNameText.text = friendInfo.displayName;
		accountNameText.ForceRebuild();
		switch (friendInfo.state)
		{
		case AccountInfo.State.Offline:
			m_StatusLocalize.SetTerm("Friends/OFFLINE");
			icon.color = m_IconDisable;
			accountNameText.color = m_AccountNameOfflineColor;
			stateText.color = m_StateOfflineColor;
			break;
		case AccountInfo.State.SteamOnline:
			m_StatusLocalize.SetTerm("Friends/STEAM ONLINE");
			icon.color = m_IconNormal;
			accountNameText.color = m_AccountNameOnlineColor;
			stateText.color = m_StateOnlineColor;
			break;
		case AccountInfo.State.Idle:
			m_StatusLocalize.SetTerm("Friends/GAME ONLINE");
			icon.color = m_IconNormal;
			accountNameText.color = m_AccountNameOnlineColor;
			stateText.color = m_StateOnlineColor;
			break;
		case AccountInfo.State.InRoom:
			m_StatusLocalize.SetTerm("Friends/CAN JOIN");
			icon.color = m_IconNormal;
			accountNameText.color = m_AccountNameOnlineColor;
			stateText.color = m_StateCanJoinColor;
			break;
		}
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(friendInfo.avatar);
		if (portraitDataByShortCode == null)
		{
			Debug.LogErrorFormat("[FriendItemFriend] SetFriendInfo portrait code does not exist, code:{0}", friendInfo.avatar);
		}
		else
		{
			icon.sprite = portraitDataByShortCode.sprite;
		}
	}
}
