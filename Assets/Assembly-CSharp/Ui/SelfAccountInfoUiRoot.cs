using System;
using System.Collections;
using ConfigData;
using I2.Loc;
using Network.Account;
using Recreate.Scripts.Network;
using Recreate.Scripts.Network.Account;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SelfAccountInfoUiRoot : MonoBehaviour, RootCanvas.IWindowShowCallbacks, AccountInfo.IInfoChangedCallbacks, ItemManager.IPortraitChangedCallback, AccountManager.ILoginCallback, PlayerBasicDataManager.IPlayerBasicDataUpdatedCallback, AccountManager.IRegisterCallback
{
	public SpriteButton accountInfoLauncher;

	public Image selfPortraitImage;

	public Text accountName;

	public TextMeshProUGUI accountId;

	public TextMeshProUGUI version;

	public SpriteButton friendEntry;

	public GameObject accountInfoRootGo;

	public SpriteButton loginButton;

	public GameObject loginText;

	public RectTransform LoginingRectTransform;

	public TextMeshProUGUI levelText;

	public RectTransform experienceRectTransform;

	public float experienceZeroWidth = 110f;

	public float experienceOneWidth = 415f;

	public ContentSizeFitter textRootContentSizeFitter;

	public ContentSizeFitter playerRootContentSizeFitter;

	public GameObject redPoint;

	private Color m_OriginAccountNameColor;

	private Color m_AccountNameColorHalfAlpha;

	private FriendUiRoot m_FriendUiRoot;

	private QueueUiRoot m_QueueUiRoot;

	private bool m_IsLogining = false;

	private void Start()
	{
		version.text = Application.version;
		UpdatePortrait(AutoCreateSingleton<ItemManager>.singleton.currentAvatar);
		SpriteButton spriteButton = loginButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnLoginButtonClicked));
		SpriteButton spriteButton2 = accountInfoLauncher;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnAccountInfoLauncherClicked));
		SpriteButton spriteButton3 = friendEntry;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnFriendEntryClicked));
		SingletonMonoBehaviour<RootCanvas>.singleton.AddWindowShowCallback(this);
		m_OriginAccountNameColor = accountName.color;
		m_AccountNameColorHalfAlpha = m_OriginAccountNameColor;
		m_AccountNameColorHalfAlpha.a *= 0.5f;
		AccountManager.singleton.AddLoginCallback(this);
		AccountManager.singleton.AddRegisterCallback(this);
		AccountManager.singleton.accountInfo.AddInfoChangedCallback(this);
		AutoCreateSingleton<ItemManager>.singleton.AddPortraitChangedCallback(this);
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.AddPlayerBasicDataUpdatedCallback(this);
		UpdateState();
		UpdateLevelExperienceData();
	}

	private void Update()
	{
		UpdateState();
		if (AccountManager.singleton.accountInfo != null && AccountManager.singleton.isAuthenticated)
		{
			accountName.text = AccountManager.singleton.accountInfo.displayName;
			accountId.text = AccountManager.singleton.accountInfo.specialId;
		}
		else
		{
			accountName.text = string.Empty;
			accountId.text = string.Empty;
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<RootCanvas>.singleton != null)
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.RemoveWindowShowCallback(this);
		}
		if (AccountManager.singleton != null)
		{
			AccountManager.singleton.RemoveLoginCallback(this);
			if (AccountManager.singleton.accountInfo != null)
			{
				AccountManager.singleton.accountInfo.RemoveInfoChangedCallback(this);
			}
		}
		AutoCreateSingleton<ItemManager>.singleton.RemovePortraitChangedCallback(this);
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.RemovePlayerBasicDataUpdatedCallback(this);
	}

	private IEnumerator ChangeSize()
	{
		textRootContentSizeFitter.enabled = false;
		yield return null;
		textRootContentSizeFitter.enabled = true;
		yield return null;
		playerRootContentSizeFitter.enabled = false;
		yield return null;
		playerRootContentSizeFitter.enabled = true;
	}

	private void UpdatePortrait(Item currentPortrait)
	{
		string shortCode = "200";
		if (currentPortrait != null)
		{
			shortCode = currentPortrait.shortCode;
		}
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(shortCode);
		selfPortraitImage.sprite = portraitDataByShortCode.sprite;
	}

	private void OnLoginButtonClicked(bool isSelected)
	{
		if (AutoCreateSingleton<SteamScript>.singleton.Check())
		{
			m_IsLogining = true;
			AccountManager.singleton.Login(null, null, AccountManager.LoginType.STEAM, AccountInfo.Role.Tester);
		}
		else
		{
			Debug.LogError("Steam should be open before starting game");
		}
	}

	private void OnAccountInfoLauncherClicked(bool isSelected)
	{
		if (SingletonMonoBehaviour<RootCanvas>.singleton.IsAccountInfoOpened())
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.DestroyAccountInfoRoot();
			return;
		}
		SingletonMonoBehaviour<RootCanvas>.singleton.CreateAccountInfoRoot();
		if (m_FriendUiRoot != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_FriendUiRoot.gameObject);
		}
	}

	private void OnFriendEntryClicked(bool isSelected)
	{
		if (m_FriendUiRoot == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "menuui";
			createUiItemTask.assetName = "FriendUiRoot";
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_FriendUiRoot = gameObject.GetComponent<FriendUiRoot>();
			SingletonMonoBehaviour<NotificationManager>.singleton.ShowRedPointTip();
			if (SingletonMonoBehaviour<RootCanvas>.singleton.IsAccountInfoOpened())
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.DestroyAccountInfoRoot();
			}
		}
		else
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_FriendUiRoot.gameObject);
		}
	}

	private void UpdateState()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode || !AccountManager.singleton.isAuthenticated || !AccountManager.singleton.accountInfo.isOnline)
		{
			loginButton.gameObject.SetActive(value: true);
			accountInfoRootGo.SetActive(value: false);
		}
		else
		{
			loginButton.gameObject.SetActive(value: false);
			accountInfoRootGo.SetActive(value: true);
		}
		bool flag = false;
		if (m_IsLogining)
		{
			flag = true;
		}
		else if (AccountManager.singleton.isAuthenticated && !AccountManager.singleton.accountInfo.isOnline)
		{
			flag = true;
		}
		if (flag)
		{
			LoginingRectTransform.gameObject.SetActive(value: true);
			loginText.SetActive(value: false);
		}
		else
		{
			LoginingRectTransform.gameObject.SetActive(value: false);
			loginText.SetActive(value: true);
		}
	}

	private void UpdateLevelExperienceData()
	{
		Debug.LogFormat("[SelfAccountInfoUiRoot] UpdateLevelExperienceData");
		if (AutoCreateSingleton<PlayerBasicDataManager>.singleton.data != null)
		{
			int level = AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.level;
			int experience = AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.experience;
			LevelExperience levelExperienceBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetLevelExperienceBy(level + 1);
			int experience2 = levelExperienceBy.experience;
			float t = (float)experience / (float)experience2;
			levelText.text = level.ToString();
			experienceRectTransform.sizeDelta = new Vector2(Mathf.Lerp(experienceZeroWidth, experienceOneWidth, t), experienceRectTransform.sizeDelta.y);
		}
	}

	void RootCanvas.IWindowShowCallbacks.OnWindowShow(bool show)
	{
		loginButton.TweenToDisabled(show);
		accountInfoLauncher.TweenToDisabled(show);
		friendEntry.TweenToDisabled(show);
		accountName.color = (show ? m_AccountNameColorHalfAlpha : m_OriginAccountNameColor);
	}

	void AccountInfo.IInfoChangedCallbacks.OnDisplayNameChanged(string oriName, string newName)
	{
		StartCoroutine(ChangeSize());
	}

	void ItemManager.IPortraitChangedCallback.OnPortraitChanged(Item portrait)
	{
		UpdatePortrait(portrait);
	}

	void AccountManager.ILoginCallback.OnLoginResult(AccountLoginResult result)
	{
		m_IsLogining = false;
		if (result.code == AccountLoginResult.AccountLoginResultCode.InQueue || result.code == AccountLoginResult.AccountLoginResultCode.ContinueQueue)
		{
			if (m_QueueUiRoot == null)
			{
				CreateUiItemTask createUiItemTask = new CreateUiItemTask
				{
					assetBundleName = "ui",
					assetName = "QueueTime"
				};
				GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
				m_QueueUiRoot = gameObject.GetComponent<QueueUiRoot>();
			}
			if (result.code == AccountLoginResult.AccountLoginResultCode.InQueue)
			{
				m_QueueUiRoot.UpdateInfo(result.numberInLine, result.timeInLine);
			}
		}
		else if (m_QueueUiRoot != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_QueueUiRoot.gameObject);
		}
		string empty = string.Empty;
		switch (result.code)
		{
		case AccountLoginResult.AccountLoginResultCode.InQueue:
		case AccountLoginResult.AccountLoginResultCode.ContinueQueue:
			return;
		case AccountLoginResult.AccountLoginResultCode.Success:
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode = false;
			AccountManager.singleton.accountInfo.AddInfoChangedCallback(this);
			return;
		case AccountLoginResult.AccountLoginResultCode.InvalidVersion:
			empty = ScriptLocalization.MessageBox.Version_too_old;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowOneButtonMessageBox(empty, delegate
			{
				Application.Quit();
			});
			return;
		}
		empty = ScriptLocalization.MessageBox.Reconnect_now_;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(empty, delegate(bool isOk)
		{
			if (isOk)
			{
				OnLoginButtonClicked(isSelected: false);
			}
		}, dontDestroyOnLoad: false, MessageBox.IconSpriteType.Warning);
	}

	void AccountManager.IRegisterCallback.OnRegisterResult(AccountRegisterResult result)
	{
		m_IsLogining = false;
		if (result.code == AccountRegisterResult.AccountRegisterResultCode.InQueue)
		{
			if (m_QueueUiRoot == null)
			{
				CreateUiItemTask createUiItemTask = new CreateUiItemTask
				{
					assetBundleName = "ui",
					assetName = "QueueTime"
				};
				GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
				m_QueueUiRoot = gameObject.GetComponent<QueueUiRoot>();
			}
			m_QueueUiRoot.UpdateInfo(result.numberInLine, result.timeInLine);
		}
		else if (m_QueueUiRoot != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_QueueUiRoot.gameObject);
		}
		if (result.code == AccountRegisterResult.AccountRegisterResultCode.Success)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode = false;
			AccountManager.singleton.accountInfo.AddInfoChangedCallback(this);
		}
		else
		{
			if (result.code != AccountRegisterResult.AccountRegisterResultCode.Error)
			{
				return;
			}
			string reconnect_now_ = ScriptLocalization.MessageBox.Reconnect_now_;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(reconnect_now_, delegate(bool isOk)
			{
				if (isOk)
				{
					OnLoginButtonClicked(isSelected: false);
				}
			}, dontDestroyOnLoad: false, MessageBox.IconSpriteType.Warning);
		}
	}

	void PlayerBasicDataManager.IPlayerBasicDataUpdatedCallback.OnPlayerBasicDataUpdated()
	{
		UpdateLevelExperienceData();
	}
}
