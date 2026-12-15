using System;
using ConfigData;
using Network.Account;
using Recreate.Scripts.Network.Account;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AccountInfoRoot : MonoBehaviour, ItemManager.IItemRefreshedCallback, PlayerBasicDataManager.IPlayerBasicDataUpdatedCallback, AccountInfo.IInfoChangedCallbacks, CustomRewiredInputModule.IPostInputProcessCallbacks, ItemManager.IPortraitChangedCallback, IEventHandler<ClientEventId>
{
	public enum BackFromSource
	{
		Default,
		NameEditor,
		AvatarChanger
	}

	private static Sprite sGoldCircleSprite;

	private static Sprite sSilverCircleSprite;

	private static Sprite sCopperCircleSprite;

	private static Sprite sGreyCircleSprite;

	private static Color sGoldLevelColor = new Color(46f / 85f, 0.4117647f, 18f / 85f, 1f);

	private static Color sSilverLevelColor = new Color(0.4392157f, 0.4392157f, 0.4392157f, 1f);

	private static Color sCopperLevelColor = new Color(39f / 85f, 26f / 85f, 0.18039216f, 1f);

	private static Color sGreyLevelColor = new Color(0.6039216f, 0.6313726f, 57f / 85f, 1f);

	public RectTransform rootRectTransform;

	public Image portrait;

	public Text wins;

	public Text winRate;

	public Text globalRanking;

	public Text level;

	public Text accountName;

	public RectTransform changeNameRectTransform;

	public Text accountId;

	public SpriteButton editButton;

	public GameObject editRoot;

	public SpriteButton editAccountNameButton;

	public SpriteButton editAccountPortraitButton;

	public ClickOutHandler clickOutHandler;

	public Text levelText;

	public Image circleImage;

	public RectTransform experienceRootRectTransform;

	public RectTransform experienceRectTransform;

	public TextMeshProUGUI experienceTextMeshProUgui;

	public float experienceZeroWidth = 68f;

	public float experienceOneWidth = 790f;

	private float m_NameIconInterval = 25f;

	private bool m_IsDestroying = false;

	private ControllerButton m_YButton = new ControllerButton("UIButtonY");

	public SelfAccountInfoUiRoot selfAccountInfoUiRoot { get; set; }

	private void Start()
	{
		AutoCreateSingleton<ItemManager>.singleton.AddItemRefreshedCallback(this);
		AutoCreateSingleton<ItemManager>.singleton.AddPortraitChangedCallback(this);
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.AddPlayerBasicDataUpdatedCallback(this);
		clickOutHandler.SetClickOutHandlerDelegate(DestroySelf);
		editRoot.SetActive(value: false);
		SpriteButton spriteButton = editButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnEditButtonClicked));
		SpriteButton spriteButton2 = editAccountNameButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnEditAccountNameButtonClicked));
		SpriteButton spriteButton3 = editAccountPortraitButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnEditAccountPortraitButtonClicked));
		UpdateItemInfo();
		UpdateAccountInfo();
		UpdateAccountSelfInfo();
		SetAccountName(AccountManager.singleton.accountInfo.displayName);
		UpdateLevelExperienceData();
		AccountManager.singleton.accountInfo.AddInfoChangedCallback(this);
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDown = (Action)Delegate.Combine(backEventListener.onBackButtonDown, new Action(DestroySelf));
		backEventListener.iconDescription = "Hint/Back";
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ReadyToStartGame, this);
	}

	private void SetAccountName(string accountNameStr)
	{
		Debug.LogFormat("[AccountInfoRoot] SetAccountName accountNameStr:{0}", accountNameStr);
		accountName.text = accountNameStr;
		RectTransform component = accountName.GetComponent<RectTransform>();
		float preferWidth = TextWidthUtil.GetPreferWidth(accountName);
		component.sizeDelta = new Vector2(preferWidth, component.sizeDelta.y);
		float x = changeNameRectTransform.sizeDelta.x;
		float num = preferWidth * component.localScale.x + m_NameIconInterval + x;
		component.anchoredPosition = new Vector2((preferWidth * component.localScale.x - num) * 0.5f, component.anchoredPosition.y);
		changeNameRectTransform.anchoredPosition = new Vector2((num - x) * 0.5f, changeNameRectTransform.anchoredPosition.y);
	}

	private void OnDestroy()
	{
		if (AccountManager.singleton != null && AccountManager.singleton.accountInfo != null)
		{
			AccountManager.singleton.accountInfo.RemoveInfoChangedCallback(this);
		}
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
		AutoCreateSingleton<ItemManager>.singleton.RemoveItemRefreshedCallback(this);
		AutoCreateSingleton<ItemManager>.singleton.RemovePortraitChangedCallback(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ReadyToStartGame, this);
		AutoCreateSingleton<PlayerBasicDataManager>.singleton.RemovePlayerBasicDataUpdatedCallback(this);
	}

	private void UpdateItemInfo()
	{
		Item currentAvatar = AutoCreateSingleton<ItemManager>.singleton.currentAvatar;
		if (currentAvatar != null)
		{
			PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(currentAvatar.shortCode);
			portrait.sprite = portraitDataByShortCode.sprite;
		}
	}

	private void UpdateAccountInfo()
	{
		Debug.LogFormat("[AccountInfoRoot] UpdateAccountInfo");
		if (AutoCreateSingleton<PlayerBasicDataManager>.singleton.data != null)
		{
			level.text = AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.level.ToString();
		}
	}

	private void UpdateAccountSelfInfo()
	{
		if (AccountManager.singleton.accountInfo != null)
		{
			accountId.text = AccountManager.singleton.accountInfo.specialId;
		}
	}

	private void UpdateLevelExperienceData()
	{
		Debug.LogFormat("[AccountInfoRoot] UpdateLevelExperienceData");
		if (AutoCreateSingleton<PlayerBasicDataManager>.singleton.data == null)
		{
			return;
		}
		int num = AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.level;
		int experience = AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.experience;
		LevelExperience levelExperienceBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetLevelExperienceBy(num + 1);
		int experience2 = levelExperienceBy.experience;
		float t = (float)experience / (float)experience2;
		levelText.text = num.ToString();
		if (num >= 30)
		{
			if (sGoldCircleSprite == null)
			{
				sGoldCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_HomeProfile_Avatar_No1");
			}
			circleImage.sprite = sGoldCircleSprite;
			levelText.color = sGoldLevelColor;
		}
		else if (num >= 20)
		{
			if (sSilverCircleSprite == null)
			{
				sSilverCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_HomeProfile_Avatar_No2");
			}
			circleImage.sprite = sSilverCircleSprite;
			levelText.color = sSilverLevelColor;
		}
		else if (num >= 10)
		{
			if (sCopperCircleSprite == null)
			{
				sCopperCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_HomeProfile_Avatar_No3");
			}
			circleImage.sprite = sCopperCircleSprite;
			levelText.color = sCopperLevelColor;
		}
		else
		{
			if (sGreyCircleSprite == null)
			{
				sGreyCircleSprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("ui", "Ui_HomeProfile_Avatar_No4");
			}
			circleImage.sprite = sGreyCircleSprite;
			levelText.color = sGreyLevelColor;
		}
		experienceTextMeshProUgui.text = $"{AutoCreateSingleton<PlayerBasicDataManager>.singleton.data.experience}XP";
		experienceRectTransform.sizeDelta = new Vector2(Mathf.Lerp(experienceZeroWidth, experienceOneWidth, t), experienceRectTransform.sizeDelta.y);
	}

	public void DestroySelf()
	{
		if (!m_IsDestroying)
		{
			BackEventListener.Get(base.gameObject).enabled = false;
			m_IsDestroying = true;
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}

	private void OnEditAccountNameButtonClicked(bool isSelected)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "AccountNameUiRoot";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		AccountNameUiRoot component = gameObject.GetComponent<AccountNameUiRoot>();
		component.uiPurposeType = AccountNameUiRoot.UiPurposeType.Change;
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void OnEditAccountPortraitButtonClicked(bool isSelected)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "AccountPortraitUiRoot";
		AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void OnEditButtonClicked(bool isSelected)
	{
		editRoot.SetActive(value: true);
	}

	void ItemManager.IItemRefreshedCallback.OnItemRefreshed()
	{
		UpdateItemInfo();
	}

	void PlayerBasicDataManager.IPlayerBasicDataUpdatedCallback.OnPlayerBasicDataUpdated()
	{
		UpdateAccountInfo();
		UpdateLevelExperienceData();
	}

	void AccountInfo.IInfoChangedCallbacks.OnDisplayNameChanged(string oriName, string newName)
	{
		SetAccountName(newName);
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_YButton))
		{
			DestroySelf();
		}
	}

	void ItemManager.IPortraitChangedCallback.OnPortraitChanged(Item portrait)
	{
		UpdateItemInfo();
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		if (eventId == ClientEventId.ReadyToStartGame)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}
}
