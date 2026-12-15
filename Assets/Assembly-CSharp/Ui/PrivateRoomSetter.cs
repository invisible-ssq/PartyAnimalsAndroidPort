using DG.Tweening;
using Network;
using Network.OrchestratorAgent;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class PrivateRoomSetter : Button3DAnimation, GamerInfoManager.IIsSelfOwnerCallback, HeoGameProperty.IIsPrivateCallback
{
	public Image lockBG;

	public Image unLockBG;

	public Image dot;

	public float buttonOffset;

	public float dotOffset;

	public Animator lockAnimator;

	public Color normalUiIconColor;

	public Color diableUiIconColor;

	public Image icon;

	public WaitingSceneUiRoot waitingSceneUiRoot;

	private float m_ButtonPosX;

	private float m_DotPosX;

	private Sequence m_DisableSequence;

	private Sequence m_LockAnim;

	private CustomEventEmitter m_CustomEventEmitter;

	protected override void Awake()
	{
		base.Awake();
		m_ButtonPosX = base.transform.localPosition.x;
		m_DotPosX = dot.transform.localPosition.x;
		waitingSceneUiRoot.privateRoomSetter = this;
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
	}

	public void Init()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
		{
			Object.Destroy(base.gameObject);
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton == null)
		{
			Debug.LogErrorFormat("[PrivateRoomSetter] Init GamerInfoManager is null");
		}
		else
		{
			UpdateState(SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner);
		}
		bool flag = SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && !string.IsNullOrEmpty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.pwdHash);
		UpdateSelectedState(flag);
		LockAnim(flag);
	}

	public void AddCallbacks()
	{
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.AddIsPrivateChangeCallback(this);
		}
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddIsSelfOwnerChangeCallback(this);
	}

	public void RemoveCallbacks()
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveIsSelfOwnerChangeCallback(this);
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.RemoveIsPrivateChangeCallback(this);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_DisableSequence);
		HelperUtil.KillTween(m_LockAnim);
		RemoveCallbacks();
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayLockButtonRelease(isSelected);
		}
		if (isSelected)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "menuui";
			createUiItemTask.assetName = "PasswordSetter";
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			PasswordInput component = gameObject.GetComponent<PasswordInput>();
			component.destroyWhenClickOk = true;
			component.FillRandomPassword();
			component.SetCallback(PasswordInputDone);
			component.SetCancelCallback(CancelCallback);
		}
		else
		{
			EventSender.SendClientToServerEvent(ServerEventId.SetPrivateRoom, bool.FalseString);
		}
	}

	public override void Disable(bool disabled)
	{
		base.Disable(disabled);
		HelperUtil.KillTween(m_DisableSequence);
		m_DisableSequence = DOTween.Sequence();
		if (disabled)
		{
			m_DisableSequence.Append(icon.DOColor(diableUiIconColor, 0.3f));
		}
		else
		{
			m_DisableSequence.Append(icon.DOColor(normalUiIconColor, 0.3f));
		}
	}

	private void LockAnim(bool isLock)
	{
		HelperUtil.KillTween(m_LockAnim);
		m_LockAnim = DOTween.Sequence();
		m_LockAnim.Append(((RectTransform)base.transform).DOAnchorPosX(isLock ? (m_ButtonPosX + buttonOffset) : m_ButtonPosX, 0.22500001f));
		m_LockAnim.Join(lockBG.DOFade(isLock ? 1 : 0, 0.22500001f));
		m_LockAnim.Join(unLockBG.DOFade((!isLock) ? 1 : 0, 0.22500001f));
		m_LockAnim.Join(((RectTransform)dot.transform).DOAnchorPosX(isLock ? (m_DotPosX + dotOffset) : m_DotPosX, 0.22500001f));
		m_LockAnim.Join(dot.DOFade(isLock ? 1 : 0, 0.22500001f));
		lockAnimator.SetBool("lock", isLock);
	}

	void GamerInfoManager.IIsSelfOwnerCallback.OnIsSelfOwnerChanged(bool isSelfOwner)
	{
		UpdateState(isSelfOwner);
	}

	private void UpdateState(bool isSelfOwner)
	{
		Disable(!isSelfOwner);
	}

	private void UpdateSelectedState(bool isPrivate)
	{
		SetSelected(isPrivate);
	}

	private void PasswordInputDone(string password)
	{
		EventSender.SendClientToServerEvent(ServerEventId.SetPrivateRoom, password);
	}

	private void CancelCallback()
	{
		UpdateSelectedState(isPrivate: false);
	}

	void HeoGameProperty.IIsPrivateCallback.OnIsPrivateChanged(bool isPrivate)
	{
		UpdateSelectedState(isPrivate);
		LockAnim(isPrivate);
	}
}
