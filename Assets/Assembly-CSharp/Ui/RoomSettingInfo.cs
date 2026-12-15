using System;
using ConfigData;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RoomSettingInfo : WindowUiBase
{
	private const string onStr = "On";

	private const string offStr = "Off";

	public Color onColor = Color.white;

	public Color offColor = Color.white;

	public Localize modeTextLocalize;

	public Text reselectCharacter;

	public Text teamSizeBalancing;

	public Text disableKnockOut;

	public Text disableWeapon;

	public Text gameTimeRatio;

	public Text maxHp;

	public Text maxStamina;

	public Text staminaRegenSpeed;

	public SpriteButton closeButton;

	public VerticalLayoutGroup modeMapsRootLayoutGroup;

	public RectTransform mapsInfoRoot;

	public RectTransform whiteBackground;

	public RectTransform infoShadow;

	public RectTransform rootShadow;

	private void Start()
	{
		string term = GlobalVariables.GameModeTypeToString(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		modeTextLocalize.SetTerm(term);
		RoomInfo currentRoomInfo = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != GlobalVariables.GameModeType.RandomSolo && SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType != GlobalVariables.GameModeType.RandomTeam)
		{
			modeMapsRootLayoutGroup.spacing = 45f;
			for (int i = 0; i < currentRoomInfo.mapIndexList.Length; i++)
			{
				int key = currentRoomInfo.mapIndexList[i];
				SelectableScene selectableSceneBy = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetSelectableSceneBy(key);
				Sprite sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("gamemap", selectableSceneBy.sceneName);
				if (sprite == null)
				{
					sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("gamemap", "Unknown");
				}
				GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "MapItemInInfo", selectableSceneBy.sceneName, mapsInfoRoot);
				MapItemInInfo component = gameObject.GetComponent<MapItemInInfo>();
				component.mapIcon.sprite = sprite;
			}
		}
		else
		{
			modeMapsRootLayoutGroup.spacing = 0f;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(mapsInfoRoot);
		LayoutRebuilder.ForceRebuildLayoutImmediate(whiteBackground);
		LayoutRebuilder.ForceRebuildLayoutImmediate(infoShadow);
		LayoutRebuilder.ForceRebuildLayoutImmediate(rootShadow);
		SetTextOn(reselectCharacter, currentRoomInfo.reselectCharacterEveryGame);
		SetTextOn(teamSizeBalancing, currentRoomInfo.teamSizeBalancing);
		SetTextOn(disableKnockOut, currentRoomInfo.isImmuneToDizzy);
		SetTextOn(disableWeapon, currentRoomInfo.disableWeapon);
		SetTextPercent(gameTimeRatio, currentRoomInfo.gameTimeRatio);
		SetTextPercent(maxHp, currentRoomInfo.maxHealthRatio);
		SetTextPercent(maxStamina, currentRoomInfo.maxPowerRatio);
		SetTextPercent(staminaRegenSpeed, currentRoomInfo.powerRegenRatio);
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
	}

	private static void SetTextPercent(Text text, float percent)
	{
		text.text = HelperUtil.FloatToString(percent);
	}

	private void SetTextOn(Text text, bool isOn)
	{
		if (isOn)
		{
			text.text = "On";
			text.color = onColor;
		}
		else
		{
			text.text = "Off";
			text.color = offColor;
		}
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	protected override void FriendInvitationAcceptHandler()
	{
		OnCloseButtonClicked(isSelected: false);
	}
}
