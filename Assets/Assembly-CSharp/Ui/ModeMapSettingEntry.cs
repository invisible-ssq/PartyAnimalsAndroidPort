using System.Text;
using DG.Tweening;
using I2.Loc;
using Network;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ModeMapSettingEntry : Button3DAnimation, GamerInfoManager.IIsSelfOwnerCallback
{
	public Text modeMapText;

	public Image modeMapImage;

	public Text infoText;

	public Image infoImage;

	public float changeIconTextTime = 0.3f;

	private Color m_NormalUiTextColor = new Color(0.36862746f, 0.36078432f, 53f / 85f, 1f);

	private Color m_NormalUiIconColor = new Color(0.36862746f, 0.36078432f, 53f / 85f, 1f);

	private Color m_DiableUiTextColor = new Color(0.36862746f, 0.36078432f, 53f / 85f, 0.5019608f);

	private Color m_DiableUiIconColor = new Color(0.36862746f, 0.36078432f, 53f / 85f, 0.5019608f);

	private const float m_ShadowDisableAlpha = 0.25f;

	private const float m_DisabledScaleZ = 0.5f;

	private Sequence m_DisableSequence;

	private Sequence m_ChangeIconTextSequence;

	protected override void Start()
	{
		base.Start();
		infoText.gameObject.SetActive(value: false);
		infoImage.gameObject.SetActive(value: false);
		UpdateDisableState(SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner);
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddIsSelfOwnerChangeCallback(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_DisableSequence);
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveIsSelfOwnerChangeCallback(this);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
		{
			SetModeAndMapsRoot setModeAndMapsRoot = SingletonMonoBehaviour<RootCanvas>.singleton.ShowSetModeAndMapsRoot(SetModeAndMapsRoot.UiPurposeType.Set);
			GlobalVariables.GameMode gameMode = HelperUtil.GetGameMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
			if (gameMode == GlobalVariables.GameMode.Random || gameMode == GlobalVariables.GameMode.Unknown)
			{
				setModeAndMapsRoot.ShowMode();
			}
			else
			{
				setModeAndMapsRoot.ShowMap();
			}
			setModeAndMapsRoot.SetConfigResultCallback(ConfigDone);
		}
		else
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "RoomSettingInfo";
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			RoomSettingInfo component = gameObject.GetComponent<RoomSettingInfo>();
		}
	}

	public override void Disable(bool disabled)
	{
		base.Disable(disabled);
		HelperUtil.KillTween(m_DisableSequence);
		m_DisableSequence = DOTween.Sequence();
		NarrowHoverMesh(0.3f);
		if (disabled)
		{
			m_DisableSequence.Append(modeMapText.DOColor(m_DiableUiTextColor, 0.3f));
			m_DisableSequence.Join(modeMapImage.DOColor(m_DiableUiIconColor, 0.3f));
			m_DisableSequence.Join(base.transform.DOScaleZ(0.5f, 0.15f));
			if (m_ShadowImage != null)
			{
				m_DisableSequence.Join(m_ShadowImage.DOFade(0.25f, 0.3f));
			}
			if (m_ShadowMesh != null)
			{
				m_DisableSequence.Join(m_ShadowMesh.material.DOFade(0.25f, 0.3f));
			}
			FadeOutHoverMesh(0.3f);
		}
		else
		{
			m_DisableSequence.Append(modeMapText.DOColor(m_NormalUiTextColor, 0.3f));
			m_DisableSequence.Join(modeMapImage.DOColor(m_NormalUiIconColor, 0.3f));
			m_DisableSequence.Join(base.transform.DOScaleZ(1f, 0.15f));
			if (m_ShadowImage != null)
			{
				m_DisableSequence.Join(m_ShadowImage.DOFade(shadowNormalAlpha, 0.3f));
			}
			if (m_ShadowMesh != null)
			{
				m_DisableSequence.Join(m_ShadowMesh.material.DOFade(shadowNormalAlpha, 0.3f));
			}
			FadeInHoverMesh(0.3f);
		}
	}

	private void UpdateDisableState(bool isOwner)
	{
		Disable(!isOwner);
	}

	private static void ConfigDone(GameMapConfigData gameMapConfigData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}={1}|", "GMT", gameMapConfigData.gameModeType);
		stringBuilder.AppendFormat("{0}={1}|", "MIL", gameMapConfigData.mapIndexListStr);
		EventSender.SendClientToServerEvent(ServerEventId.UpdateRoomSettings, stringBuilder.ToString());
		string changes_are_saved_successfully = ScriptLocalization.Tips.Changes_are_saved_successfully;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(changes_are_saved_successfully);
	}

	void GamerInfoManager.IIsSelfOwnerCallback.OnIsSelfOwnerChanged(bool isSelfOwner)
	{
		UpdateDisableState(isSelfOwner);
	}
}
