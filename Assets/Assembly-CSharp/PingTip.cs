using Ui;
using UnityEngine;
using UnityEngine.UI;

public class PingTip : SbBehaviour
{
	public Transform tipPlaceHolder;

	public Color pingSuperHighColor;

	public Color pingHighColor;

	public Color pingMiddleColor;

	public Color pingLowColor;

	public RoomUiItem roomUiItem;

	private Button3DAnimation m_RoomUiItem3DAnimation;

	private const int kMaxPingForDisplay = 999;

	public int ping { get; set; }

	protected override void Awake()
	{
		base.Awake();
		m_RoomUiItem3DAnimation = roomUiItem.GetComponent<Button3DAnimation>();
	}

	private void OnDisable()
	{
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null && SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo != null)
		{
			Object.Destroy(SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null && SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo != null)
		{
			Object.Destroy(SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		ShowPingTip(show: false);
		roomUiItem.OnJoinClicked();
	}

	protected override void OnButtonDown(bool isSelected)
	{
		ShowPingTip(show: false);
		m_RoomUiItem3DAnimation.ButtonDownAnim();
	}

	protected override void OnButtonUp(bool isSelected)
	{
		m_RoomUiItem3DAnimation.ButtonUpAnim();
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		ShowPingTip(show: true);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		ShowPingTip(show: false);
	}

	private void ShowPingTip(bool show)
	{
		if (show)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = "PingTip";
			createUiItemTask.parentTransform = SingletonMonoBehaviour<MenuUiRoot>.singleton.onlineMenu.transform;
			createUiItemTask.uiType = UiType._3D;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo.transform.position = tipPlaceHolder.position;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo.transform.rotation = tipPlaceHolder.rotation;
			UpdatePingText(SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo.GetComponent<TipText>().tipText);
		}
		else
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(SingletonMonoBehaviour<MenuUiRoot>.singleton.pingTipGo);
		}
	}

	private void UpdatePingText(Text text)
	{
		Color color = ((ping < 30) ? pingLowColor : ((ping >= 30 && ping < 60) ? pingMiddleColor : ((ping < 60 || ping >= 100) ? pingSuperHighColor : pingHighColor)));
		if (ping > 999)
		{
			ping = 999;
		}
		text.color = color;
		text.text = ping + " ms";
	}
}
