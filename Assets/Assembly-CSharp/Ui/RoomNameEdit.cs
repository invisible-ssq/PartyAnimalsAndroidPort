using System.Collections;
using System.Text;
using Crosstales.BWF;
using Crosstales.BWF.Model;
using DG.Tweening;
using I2.Loc;
using Network;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RoomNameEdit : SbBehaviour, GamerInfoManager.IIsSelfOwnerCallback
{
	public float animationTime = 0.15f;

	public InputField roomNameInputField;

	public Image inputFieldRaycastTarget;

	public Image leftMask;

	public Image buttonBox;

	public Text roomNameText;

	public Text placeHolder;

	public Text mode;

	public CanvasGroup editButton;

	public Image roomNameBG;

	public Shadow roomNameBGShadow;

	public Color roomNameBGNormalColor;

	public Color roomNameBGSelectColor;

	public Color roomNameBGShadowNormalColor;

	public Color roomNameBGShadowSelectColor;

	public float nonEditPaddingNoEllipsis = -10f;

	public float offsetBetweenEllipsisAndButton;

	public float offset = 100f;

	public float editMaxLength;

	public float placeHolderMaxLength;

	public float normalBrightRadio = 1f;

	public float hoverBrightRadio = 1.1f;

	public float pressBrightRadio = 1f;

	public Vector2 editAnchoredPosition;

	public Color placeHolderNonEditColor;

	public Color placeHolderEditColor;

	public Color placeHolderHideColor;

	public Color roomNameTextEditColor;

	public Color roomNameTextNonEditColor;

	private RectTransform m_EditButtonTrans;

	private RectTransform m_RoomNameRectTrans;

	private Sequence m_Fade;

	private Sequence m_AnimationSequence;

	private Sequence m_RoomNameBGFade;

	private Tweener m_Bright;

	private Tweener m_FadeEditButton;

	private Vector2 m_OriginAnchoredPosition;

	private float m_EditButtonOriginPosY;

	private string m_OldRoomName;

	private bool m_IsEditing;

	private AutoStrText m_RoomNameAutoStr;

	public AutoStrText placeHolderAutoStr;

	private float m_MaxDelaySetNameTime = 0.5f;

	private float m_InputBoxOriginHeight;

	private float m_InputBoxOriginWidth;

	private Coroutine m_EditCheckCoroutine;

	private bool isCheckingEditDone;

	private RoomNameInputFieldState m_RoomNameInputFieldState;

	private float m_EllipsisLength;

	private Navigation m_NoneNavigation = new Navigation
	{
		mode = Navigation.Mode.None
	};

	public bool isEditing
	{
		get
		{
			return m_IsEditing;
		}
		set
		{
			if (m_IsEditing != value)
			{
				m_IsEditing = value;
				placeHolder.color = (m_IsEditing ? placeHolderHideColor : placeHolderNonEditColor);
				roomNameText.color = (m_IsEditing ? roomNameTextEditColor : roomNameTextNonEditColor);
				if (m_IsEditing)
				{
					float width = placeHolderAutoStr.GetWidth(m_OldRoomName);
					float x = Mathf.Min(width, editMaxLength);
					placeHolder.rectTransform.sizeDelta = new Vector2(x, placeHolder.rectTransform.sizeDelta.y);
					placeHolderAutoStr.text = m_OldRoomName;
					placeHolderAutoStr.CalculateShowString();
				}
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_RoomNameRectTrans = (RectTransform)roomNameInputField.transform;
		m_InputBoxOriginWidth = m_RoomNameRectTrans.sizeDelta.x;
		m_InputBoxOriginHeight = m_RoomNameRectTrans.sizeDelta.y;
		m_OriginAnchoredPosition = m_RoomNameRectTrans.anchoredPosition;
		m_EditButtonTrans = (RectTransform)editButton.transform;
		m_EditButtonOriginPosY = m_EditButtonTrans.anchoredPosition.y;
		inputFieldRaycastTarget.raycastTarget = false;
		roomNameInputField.navigation = m_NoneNavigation;
		m_RoomNameInputFieldState = roomNameInputField.GetComponent<RoomNameInputFieldState>();
		m_RoomNameAutoStr = roomNameText.GetComponent<AutoStrText>();
		editButton.blocksRaycasts = false;
		editButton.alpha = 0f;
		roomNameBG.color = roomNameBGNormalColor;
		roomNameBGShadow.effectColor = roomNameBGShadowNormalColor;
		placeHolder.color = placeHolderNonEditColor;
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddIsSelfOwnerChangeCallback(this);
	}

	private void Update()
	{
		if (!isEditing)
		{
			return;
		}
		float width = m_RoomNameAutoStr.GetWidth(roomNameInputField.text);
		if (width + offset <= editMaxLength)
		{
			roomNameText.alignment = TextAnchor.MiddleLeft;
		}
		else
		{
			roomNameText.alignment = TextAnchor.MiddleRight;
		}
		IncreaseRoomNameWidth(editMaxLength);
		if (isCheckingEditDone && !roomNameInputField.isFocused)
		{
			EditDone(isAccept: true);
		}
		if (isEditing)
		{
			if (string.IsNullOrEmpty(roomNameText.text))
			{
				placeHolder.color = placeHolderEditColor;
			}
			else
			{
				placeHolder.color = placeHolderHideColor;
			}
		}
	}

	private void OnDisable()
	{
		placeHolder.text = string.Empty;
		roomNameInputField.text = string.Empty;
		isCheckingEditDone = false;
		FadeEditButton(0f, 0f);
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Fade);
		HelperUtil.KillTween(m_AnimationSequence);
		HelperUtil.KillTween(m_RoomNameBGFade);
		HelperUtil.KillTween(m_Bright);
		HelperUtil.KillTween(m_FadeEditButton);
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveIsSelfOwnerChangeCallback(this);
		}
	}

	private void IncreaseRoomNameWidth(float width)
	{
		m_AnimationSequence = DOTween.Sequence();
		m_AnimationSequence.Append(m_RoomNameRectTrans.DOSizeDelta(new Vector2(width, m_InputBoxOriginHeight), animationTime, snapping: true));
		m_AnimationSequence.Join(m_EditButtonTrans.DOAnchorPos(new Vector2(width * m_RoomNameRectTrans.localScale.x + nonEditPaddingNoEllipsis, m_EditButtonOriginPosY), animationTime));
		if (roomNameText.alignment == TextAnchor.MiddleRight)
		{
			m_AnimationSequence.Join(leftMask.DOFade(1f, animationTime));
		}
		else
		{
			m_AnimationSequence.Join(leftMask.DOFade(0f, animationTime));
		}
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		HelperUtil.KillTween(m_Bright);
		m_Bright = buttonBox.material.DOFloat(hoverBrightRadio, "_Bright", animationTime);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_Bright);
		m_Bright = buttonBox.material.DOFloat(normalBrightRadio, "_Bright", animationTime);
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		HelperUtil.KillTween(m_Bright);
		m_Bright = buttonBox.material.DOFloat(pressBrightRadio, "_Bright", animationTime);
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		HelperUtil.KillTween(m_Bright);
		m_Bright = buttonBox.material.DOFloat(normalBrightRadio, "_Bright", animationTime);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		inputFieldRaycastTarget.raycastTarget = true;
		roomNameInputField.navigation = Navigation.defaultNavigation;
		roomNameInputField.text = SingletonMonoBehaviour<RoomInfoManager>.singleton.roomName;
		m_OldRoomName = roomNameInputField.text;
		RoomNameBGFadeIn(animationTime);
		float num = m_RoomNameAutoStr.GetWidth(roomNameInputField.text) + offset;
		if (num > editMaxLength)
		{
			roomNameText.alignment = TextAnchor.MiddleRight;
		}
		else
		{
			roomNameText.alignment = TextAnchor.MiddleLeft;
		}
		IncreaseRoomNameWidth(editMaxLength);
		HelperUtil.KillTween(m_Fade);
		m_Fade = DOTween.Sequence();
		m_Fade.Append(mode.DOFade(0f, animationTime));
		m_Fade.Join(m_RoomNameRectTrans.DOAnchorPos(editAnchoredPosition, animationTime));
		m_Fade.Join(FadeEditButton(0f, animationTime));
		m_Fade.OnComplete(delegate
		{
			roomNameInputField.ActivateInputField();
			isEditing = true;
			if (m_EditCheckCoroutine != null)
			{
				StopCoroutine(m_EditCheckCoroutine);
				m_EditCheckCoroutine = null;
			}
			m_EditCheckCoroutine = StartCoroutine(EditCheckDelay());
		});
	}

	private IEnumerator EditCheckDelay()
	{
		yield return null;
		yield return null;
		if (isEditing)
		{
			isCheckingEditDone = true;
		}
	}

	public void EditDone(bool isAccept)
	{
		isEditing = false;
		isCheckingEditDone = false;
		inputFieldRaycastTarget.raycastTarget = false;
		m_RoomNameInputFieldState.FadeOutHover();
		roomNameInputField.navigation = m_NoneNavigation;
		if (isAccept)
		{
			if (string.IsNullOrEmpty(roomNameInputField.text))
			{
				roomNameInputField.text = m_OldRoomName;
			}
			else if (BWFManager.Contains(roomNameInputField.text, ManagerMask.BadWord))
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(ScriptLocalization.Tips.InvalidRoomName);
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("{0}={1}|", "RM", roomNameInputField.text);
				EventSender.SendClientToServerEvent(ServerEventId.UpdateRoomSettings, stringBuilder.ToString());
			}
		}
		else
		{
			roomNameInputField.text = m_OldRoomName;
		}
		RoomNameBGFadeOut(animationTime);
		StartCoroutine(SetNewRoomName(roomNameInputField.text, isSelfOwner: true));
	}

	private IEnumerator SetNewRoomName(string newFullRoomName, bool isSelfOwner)
	{
		Debug.LogFormat("[RoomNameEdit] SetNewRoomName newFullRoomName: {0}, isSelfOwner: {1}", newFullRoomName, isSelfOwner);
		if (placeHolderAutoStr != null)
		{
			float fullTextWidth = placeHolderAutoStr.GetWidth(newFullRoomName);
			float desWidth = Mathf.Min(fullTextWidth, placeHolderMaxLength);
			if (placeHolder != null)
			{
				placeHolder.rectTransform.sizeDelta = new Vector2(desWidth, placeHolder.rectTransform.sizeDelta.y);
			}
			placeHolderAutoStr.text = newFullRoomName;
			placeHolderAutoStr.CalculateShowString();
		}
		yield return null;
		if (placeHolderAutoStr != null)
		{
			float setupTime = Time.realtimeSinceStartup;
			while (string.IsNullOrEmpty(placeHolder.text) && Time.realtimeSinceStartup - setupTime < m_MaxDelaySetNameTime)
			{
				placeHolderAutoStr.text = newFullRoomName;
				placeHolderAutoStr.CalculateShowString();
				Debug.LogFormat("[RoomNameEdit] SetNewRoomName placeHolder.text: {0}", placeHolder.text);
				yield return null;
			}
		}
		HelperUtil.KillTween(m_Fade);
		m_Fade = DOTween.Sequence();
		m_Fade.Append(mode.DOFade(1f, animationTime));
		m_Fade.Join(m_RoomNameRectTrans.DOAnchorPos(m_OriginAnchoredPosition, animationTime));
		m_Fade.Join(m_RoomNameRectTrans.DOSizeDelta(new Vector2(m_InputBoxOriginWidth, m_InputBoxOriginHeight), animationTime, snapping: true));
		m_Fade.Join(leftMask.DOFade(0f, animationTime));
		m_Fade.OnComplete(delegate
		{
			float width = placeHolderAutoStr.GetWidth(placeHolder.text);
			Sequence s = DOTween.Sequence();
			s.Append(m_EditButtonTrans.DOAnchorPos(new Vector2((width + offsetBetweenEllipsisAndButton * 2f) * m_RoomNameRectTrans.localScale.x, m_EditButtonOriginPosY), 0f));
			s.Join(FadeEditButton(isSelfOwner ? 1 : 0, 0f));
		});
	}

	private Tweener FadeEditButton(float alpha, float time)
	{
		editButton.blocksRaycasts = false;
		HelperUtil.KillTween(m_FadeEditButton);
		m_FadeEditButton = editButton.DOFade(alpha, time).OnComplete(delegate
		{
			if (alpha > 0f)
			{
				editButton.blocksRaycasts = true;
			}
		});
		return m_FadeEditButton;
	}

	private void RoomNameBGFadeOut(float time)
	{
		RoomNameBGFade(roomNameBGNormalColor, roomNameBGShadowNormalColor, time);
	}

	private void RoomNameBGFadeIn(float time)
	{
		RoomNameBGFade(roomNameBGSelectColor, roomNameBGShadowSelectColor, time);
	}

	private void RoomNameBGFade(Color bgColor, Color bgShadowColor, float time)
	{
		HelperUtil.KillTween(m_RoomNameBGFade);
		m_RoomNameBGFade = DOTween.Sequence();
		m_RoomNameBGFade.Append(roomNameBG.DOColor(bgColor, time));
		m_RoomNameBGFade.Join(DOTween.To(() => roomNameBGShadow.effectColor, delegate(Color x)
		{
			roomNameBGShadow.effectColor = x;
		}, bgShadowColor, animationTime));
	}

	public void UpdateRoomName(bool isSelfOwner, string newRoomName)
	{
		SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(SetNewRoomName(newRoomName, isSelfOwner));
	}

	void GamerInfoManager.IIsSelfOwnerCallback.OnIsSelfOwnerChanged(bool isSelfOwner)
	{
		string text = ((SingletonMonoBehaviour<RoomInfoManager>.singleton != null) ? SingletonMonoBehaviour<RoomInfoManager>.singleton.roomName : string.Empty);
		Debug.LogFormat("[RoomNameEdit] OnIsSelfOwnerChanged isSelfOwner: {0}, newRoomName: {1}", isSelfOwner, text);
		UpdateRoomName(isSelfOwner, text);
	}
}
