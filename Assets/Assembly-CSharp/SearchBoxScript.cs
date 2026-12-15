using System;
using System.Collections.Generic;
using DG.Tweening;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SearchBoxScript : MonoBehaviour
{
	public AnimationCurve stretchCurve;

	public AnimationCurve shrinkCurve;

	public Color normalColor;

	public Color pressedColor;

	public float pressedScaleZ;

	public List<MeshRenderer> meshList;

	public int hoverImageRenderQueue;

	public float hoverEdge;

	public float hoverStretchEdgeRadio;

	public Transform meshRoot;

	public Image hoverImage;

	public float searchBoxStretchWidth;

	public ClearKeyScript clearKeyScript;

	public CustomInputField inputField;

	public Text placeHolder;

	public Text contentText;

	public Image shadowImage;

	public float animationTime = 0.15f;

	public float incrementStretchStartLength;

	public float incrementStretchEndLength;

	private float m_SearchBoxOriginWidth;

	private float m_SearchBoxOriginHeight;

	private float m_FadeInOutTime = 0.4f;

	private float m_BreathInTime = 0.8f;

	private float m_BreathOutTime = 1f;

	private float m_MinRadio = 0.7f;

	private float m_HoverStretchEdge;

	private Sequence m_HoverImageSequence;

	private Sequence m_HoverImage2ndSequence;

	private Sequence m_Transition;

	private Sequence m_AnimationSequence;

	private Sequence m_MeshSequence;

	private Tweener m_FadeHoverImage;

	private bool m_IsStretched;

	private int m_OldLength;

	private CanvasGroup m_ClearKeyCanvasGroup;

	private CustomEventEmitter m_CustomEventEmitter;

	private bool m_IsPressing;

	private bool m_IsHovering;

	private RectTransform m_HoverImageTrans;

	private Vector2 m_OriginOffsetMax;

	private Vector2 m_OriginOffsetMin;

	private Vector2 m_NewMaxOffsetMax;

	private Vector2 m_NewMaxOffsetMin;

	private Vector2 m_NewMinOffsetMax;

	private Vector2 m_NewMinOffsetMin;

	private Vector2 m_NewStretchOffsetMax;

	private Vector2 m_NewStretchOffsetMin;

	private float m_Param1 = 13.4145f;

	private float m_Param2 = 88.43f;

	public bool isStretched
	{
		get
		{
			return m_IsStretched;
		}
		set
		{
			m_IsStretched = value;
			if (m_IsStretched)
			{
				m_OldLength = 0;
			}
		}
	}

	public bool isPressing
	{
		get
		{
			return m_IsPressing;
		}
		set
		{
			m_IsPressing = value;
		}
	}

	public bool isHovering
	{
		get
		{
			return m_IsHovering;
		}
		set
		{
			m_IsHovering = value;
		}
	}

	public bool isSearchValid => inputField.text.Length > 0;

	private void Awake()
	{
		EventTriggerListener eventTriggerListener = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onClick, new Action<PointerEventData>(OnClick));
		EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener2.onEnter = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener2.onEnter, new Action<PointerEventData>(OnEnter));
		EventTriggerListener eventTriggerListener3 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener3.onExit = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener3.onExit, new Action<PointerEventData>(OnExit));
		EventTriggerListener eventTriggerListener4 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener4.onDown = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener4.onDown, new Action<PointerEventData>(OnDown));
		EventTriggerListener eventTriggerListener5 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener5.onUp = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener5.onUp, new Action<PointerEventData>(OnUp));
		EventTriggerListener eventTriggerListener6 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener6.onSubmit = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener6.onSubmit, new Action<BaseEventData>(OnSubmit));
		EventTriggerListener eventTriggerListener7 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener7.onSelect = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener7.onSelect, new Action<BaseEventData>(OnSelect));
		EventTriggerListener eventTriggerListener8 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener8.onDeselect = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener8.onDeselect, new Action<BaseEventData>(OnDeselect));
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
		m_SearchBoxOriginWidth = ((RectTransform)base.transform).sizeDelta.x;
		m_SearchBoxOriginHeight = ((RectTransform)base.transform).sizeDelta.y;
		m_ClearKeyCanvasGroup = clearKeyScript.GetComponent<CanvasGroup>();
		inputField = GetComponent<CustomInputField>();
		inputField.onEndEdit.AddListener(delegate(string contentText)
		{
			if (string.IsNullOrEmpty(contentText) && (!clearKeyScript || !clearKeyScript.isHoverClearKey))
			{
				ShrinkSearchBox();
			}
		});
		clearKeyScript.gameObject.SetActive(value: false);
		isStretched = false;
		m_IsPressing = false;
		contentText.alignment = TextAnchor.MiddleLeft;
		ShowInputFieldCaret(show: false);
		m_HoverImageTrans = hoverImage.rectTransform;
		m_OriginOffsetMax = m_HoverImageTrans.offsetMax;
		m_OriginOffsetMin = m_HoverImageTrans.offsetMin;
		m_NewMaxOffsetMax = m_OriginOffsetMax + new Vector2(hoverEdge, hoverEdge);
		m_NewMaxOffsetMin = m_OriginOffsetMin - new Vector2(hoverEdge, hoverEdge);
		m_NewMinOffsetMax = m_OriginOffsetMax + new Vector2(hoverEdge * m_MinRadio, hoverEdge * m_MinRadio);
		m_NewMinOffsetMin = m_OriginOffsetMin - new Vector2(hoverEdge * m_MinRadio, hoverEdge * m_MinRadio);
		m_HoverStretchEdge = hoverEdge * hoverStretchEdgeRadio;
		m_NewStretchOffsetMax = m_OriginOffsetMax + new Vector2(m_HoverStretchEdge, m_HoverStretchEdge);
		m_NewStretchOffsetMin = m_OriginOffsetMin - new Vector2(m_HoverStretchEdge, m_HoverStretchEdge);
	}

	private void Start()
	{
		hoverImage.material.renderQueue = hoverImageRenderQueue;
	}

	private void Update()
	{
		if (!m_IsStretched)
		{
			return;
		}
		int widthOfContentText = GetWidthOfContentText(contentText.text);
		if (widthOfContentText != m_OldLength)
		{
			float time = m_Param1 / ((float)Mathf.Abs(widthOfContentText - m_OldLength) + m_Param2);
			if ((float)widthOfContentText > incrementStretchStartLength && (float)widthOfContentText < incrementStretchEndLength)
			{
				IncreaseSearchBoxWidth(searchBoxStretchWidth + ((float)widthOfContentText - incrementStretchStartLength) * contentText.transform.localScale.x, time);
			}
			else if ((float)widthOfContentText <= incrementStretchStartLength)
			{
				IncreaseSearchBoxWidth(searchBoxStretchWidth, time);
			}
			else if ((float)widthOfContentText >= incrementStretchEndLength)
			{
				IncreaseSearchBoxWidth(searchBoxStretchWidth + (incrementStretchEndLength - incrementStretchStartLength) * contentText.transform.localScale.x, time);
			}
			m_OldLength = widthOfContentText;
		}
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_HoverImageSequence);
		HelperUtil.KillTween(m_HoverImage2ndSequence);
		HelperUtil.KillTween(m_Transition);
		HelperUtil.KillTween(m_AnimationSequence);
		HelperUtil.KillTween(m_MeshSequence);
		HelperUtil.KillTween(m_FadeHoverImage);
	}

	private void OnUp(PointerEventData eventData)
	{
		isPressing = false;
		if (!isStretched)
		{
			ChangePressToSelected();
			if (isHovering)
			{
				FadeSearchMesh(0f, 0f);
				PlayAllHoverAnim();
				return;
			}
			PressUpAnim();
			KillAllHoverAnim();
			FadeInHoverImage(0f);
			NarrowHover(0f);
			ChangeSelectedToNormal();
		}
	}

	private void OnDown(PointerEventData eventData)
	{
		m_IsPressing = true;
		if (!m_IsStretched)
		{
			ChangeNormalToPress();
			PressDownAnim(null);
		}
		PauseAllHoverAnim();
	}

	private void OnExit(PointerEventData eventData)
	{
		isHovering = false;
		if (!isStretched)
		{
			if (isPressing)
			{
				PressUpAnim();
				ChangePressToNormal();
				FadeOutHoverImage(animationTime);
			}
			else
			{
				NarrowHover(m_FadeInOutTime);
			}
		}
		else if (!inputField.isFocused)
		{
			NarrowHover(m_FadeInOutTime);
		}
	}

	private void OnEnter(PointerEventData eventData)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayHover(obj: true);
		}
		isHovering = true;
		if (!isStretched)
		{
			if (isPressing)
			{
				FadeInHoverImage(animationTime);
				ChangeNormalToPress();
				PressDownAnim(null);
			}
			else
			{
				ExpandHover();
			}
		}
		else
		{
			ExpandHover();
		}
	}

	private void OnClick(PointerEventData eventData)
	{
		SearchOnClick();
	}

	private void OnSubmit(BaseEventData obj)
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayRelease(obj: true);
		}
		if (!m_IsStretched)
		{
			ChangePressToSelected();
			FadeSearchMesh(0f, 0f);
			PlayAllHoverAnim();
		}
		OnClick(null);
	}

	private void OnSelect(BaseEventData eventData)
	{
		if (eventData is AxisEventData)
		{
			if (m_CustomEventEmitter != null)
			{
				m_CustomEventEmitter.PlayHover(obj: true);
			}
			isHovering = true;
			ExpandHover();
		}
	}

	private void OnDeselect(BaseEventData eventData)
	{
		if (!clearKeyScript || !clearKeyScript.isHoverClearKey)
		{
			isHovering = false;
			if (inputField.text == string.Empty)
			{
				ShrinkSearchBox();
				NarrowHover(0f);
			}
			else if (!inputField.isFocused)
			{
				OnExit(null);
			}
			else
			{
				ShowInputFieldCaret(show: false);
				NarrowHover(m_FadeInOutTime);
			}
		}
	}

	public void SearchOnClick()
	{
		if (!m_IsStretched)
		{
			StretchSearchBox();
		}
	}

	private void StretchSearchBox()
	{
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.disableAllSounds = true;
		}
		ShowInputFieldCaret(show: true);
		clearKeyScript.gameObject.SetActive(value: true);
		m_ClearKeyCanvasGroup.DOFade(0f, 0f);
		isStretched = true;
		PauseAllHoverAnim();
		HelperUtil.KillTween(m_AnimationSequence);
		m_AnimationSequence = DOTween.Sequence();
		m_AnimationSequence.Append((base.transform as RectTransform).DOSizeDelta(new Vector2(searchBoxStretchWidth, m_SearchBoxOriginHeight), animationTime, snapping: true).SetEase(stretchCurve));
		m_AnimationSequence.Join(m_ClearKeyCanvasGroup.DOFade(1f, animationTime));
		m_AnimationSequence.Join(placeHolder.DOFade(0f, animationTime));
		m_AnimationSequence.Join(DOTween.To(() => m_HoverImageTrans.offsetMax, delegate(Vector2 x)
		{
			m_HoverImageTrans.offsetMax = x;
		}, m_NewStretchOffsetMax, animationTime));
		m_AnimationSequence.Join(DOTween.To(() => m_HoverImageTrans.offsetMin, delegate(Vector2 x)
		{
			m_HoverImageTrans.offsetMin = x;
		}, m_NewStretchOffsetMin, animationTime));
		m_AnimationSequence.OnComplete(delegate
		{
			inputField.ActivateInputField();
			Color color = new Color(normalColor.r, normalColor.g, normalColor.b, 0f);
			for (int i = 0; i < meshList.Count; i++)
			{
				MeshRenderer meshRenderer = meshList[i];
				meshRenderer.material.color = color;
			}
		});
	}

	private void IncreaseSearchBoxWidth(float length, float time)
	{
		m_AnimationSequence = DOTween.Sequence();
		m_AnimationSequence.Append((base.transform as RectTransform).DOSizeDelta(new Vector2(length, m_SearchBoxOriginHeight), time));
	}

	public void ShrinkSearchBox()
	{
		if (!isStretched)
		{
			return;
		}
		ShowInputFieldCaret(show: false);
		isStretched = false;
		HelperUtil.KillTween(m_AnimationSequence);
		m_AnimationSequence = DOTween.Sequence();
		m_AnimationSequence.Append(m_ClearKeyCanvasGroup.DOFade(0f, animationTime));
		m_AnimationSequence.Join((base.transform as RectTransform).DOSizeDelta(new Vector2(m_SearchBoxOriginWidth, m_SearchBoxOriginHeight), animationTime, snapping: true).SetEase(shrinkCurve));
		m_AnimationSequence.Join(placeHolder.DOFade(1f, animationTime));
		m_AnimationSequence.OnComplete(delegate
		{
			clearKeyScript.gameObject.SetActive(value: false);
			if (m_CustomEventEmitter != null)
			{
				m_CustomEventEmitter.disableAllSounds = false;
			}
		});
		OnSearchBoxShrink();
	}

	private void ExpandHover()
	{
		HelperUtil.KillTween(m_HoverImageSequence);
		HelperUtil.KillTween(m_HoverImage2ndSequence);
		m_HoverImageSequence = DOTween.Sequence();
		m_HoverImageSequence.Append(DOTween.To(() => m_HoverImageTrans.offsetMax, delegate(Vector2 x)
		{
			m_HoverImageTrans.offsetMax = x;
		}, m_NewMaxOffsetMax, m_FadeInOutTime));
		m_HoverImageSequence.Join(DOTween.To(() => m_HoverImageTrans.offsetMin, delegate(Vector2 x)
		{
			m_HoverImageTrans.offsetMin = x;
		}, m_NewMaxOffsetMin, m_FadeInOutTime));
		m_HoverImageSequence.SetEase(Ease.OutQuart).OnComplete(delegate
		{
			m_HoverImageSequence = DOTween.Sequence();
			m_HoverImageSequence.Append(DOTween.To(() => m_HoverImageTrans.offsetMax, delegate(Vector2 x)
			{
				m_HoverImageTrans.offsetMax = x;
			}, m_NewMinOffsetMax, m_BreathOutTime)).SetEase(Ease.InOutQuad);
			m_HoverImageSequence.Append(DOTween.To(() => m_HoverImageTrans.offsetMax, delegate(Vector2 x)
			{
				m_HoverImageTrans.offsetMax = x;
			}, m_NewMaxOffsetMax, m_BreathInTime)).SetEase(Ease.InOutQuad);
			m_HoverImageSequence.SetLoops(-1);
			m_HoverImage2ndSequence = DOTween.Sequence();
			m_HoverImage2ndSequence.Append(DOTween.To(() => m_HoverImageTrans.offsetMin, delegate(Vector2 x)
			{
				m_HoverImageTrans.offsetMin = x;
			}, m_NewMinOffsetMin, m_BreathOutTime)).SetEase(Ease.InOutQuad);
			m_HoverImage2ndSequence.Append(DOTween.To(() => m_HoverImageTrans.offsetMin, delegate(Vector2 x)
			{
				m_HoverImageTrans.offsetMin = x;
			}, m_NewMaxOffsetMin, m_BreathInTime)).SetEase(Ease.InOutQuad);
			m_HoverImage2ndSequence.SetLoops(-1);
		});
	}

	private void NarrowHover(float time)
	{
		HelperUtil.KillTween(m_HoverImageSequence);
		HelperUtil.KillTween(m_HoverImage2ndSequence);
		m_HoverImageSequence = DOTween.Sequence();
		m_HoverImageSequence.Append(DOTween.To(() => m_HoverImageTrans.offsetMax, delegate(Vector2 x)
		{
			m_HoverImageTrans.offsetMax = x;
		}, m_OriginOffsetMax, time));
		m_HoverImageSequence.Join(DOTween.To(() => m_HoverImageTrans.offsetMin, delegate(Vector2 x)
		{
			m_HoverImageTrans.offsetMin = x;
		}, m_OriginOffsetMin, time));
		m_HoverImageSequence.SetEase(Ease.OutQuart);
	}

	private int GetWidthOfContentText(string message)
	{
		int num = 0;
		Font font = contentText.font;
		char[] array = message.ToCharArray();
		char[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			char ch = array2[i];
			font.RequestCharactersInTexture(ch.ToString(), contentText.fontSize, contentText.fontStyle);
			font.GetCharacterInfo(ch, out var info, contentText.fontSize);
			num += info.advance;
		}
		return num;
	}

	private void ShowInputFieldCaret(bool show)
	{
		if (inputField != null)
		{
			Color caretColor = inputField.caretColor;
			caretColor = new Color(caretColor.r, caretColor.g, caretColor.b, show ? 1 : 0);
			inputField.caretColor = caretColor;
		}
	}

	private void FadeSearchMesh(float alpha, float time)
	{
		HelperUtil.KillTween(m_MeshSequence);
		m_MeshSequence = DOTween.Sequence();
		for (int i = 0; i < meshList.Count; i++)
		{
			MeshRenderer meshRenderer = meshList[i];
			m_MeshSequence.Join(meshRenderer.material.DOFade(alpha, time));
		}
	}

	private void PressDownAnim(Action onComplete)
	{
		PressAnim(pressedScaleZ, pressedColor, animationTime, onComplete);
	}

	private void PressUpAnim()
	{
		HelperUtil.KillTween(m_MeshSequence);
		m_MeshSequence = DOTween.Sequence();
		m_MeshSequence.SetDelay(0.1f);
		m_MeshSequence.Append(meshRoot.DOScaleZ(1f, 0f));
		for (int i = 0; i < meshList.Count; i++)
		{
			MeshRenderer meshRenderer = meshList[i];
			m_MeshSequence.Join(meshRenderer.material.DOColor(normalColor, 0f));
		}
	}

	private void PressAnim(float scaleValue, Color color, float time, Action onComplete)
	{
		HelperUtil.KillTween(m_MeshSequence);
		m_MeshSequence = DOTween.Sequence();
		m_MeshSequence.Append(meshRoot.DOScaleZ(scaleValue, time));
		for (int i = 0; i < meshList.Count; i++)
		{
			MeshRenderer meshRenderer = meshList[i];
			m_MeshSequence.Join(meshRenderer.material.DOColor(color, time));
		}
		if (onComplete != null)
		{
			m_MeshSequence.OnComplete(delegate
			{
				onComplete();
			});
		}
	}

	private void OnSearchBoxShrink()
	{
		PressUpAnim();
		ChangeSelectedToNormal();
	}

	private void ChangeShadowStatus(float shadowAlpha, float shadowFadeTime)
	{
		HelperUtil.KillTween(m_Transition);
		m_Transition = DOTween.Sequence();
		m_Transition.Append(shadowImage.DOFade(shadowAlpha, shadowFadeTime));
	}

	public void ChangeNormalToPress()
	{
		ChangeShadowStatus(0.2f, animationTime);
	}

	public void ChangePressToNormal()
	{
		ChangeShadowStatus(0.627f, animationTime);
	}

	public void ChangePressToSelected()
	{
		ChangeShadowStatus(0f, 0f);
	}

	public void ChangeSelectedToNormal()
	{
		HelperUtil.KillTween(m_Transition);
		m_Transition = DOTween.Sequence();
		m_Transition.Append(shadowImage.DOFade(0.627f, animationTime / 2f).SetDelay(animationTime / 2f));
	}

	private void PlayAllHoverAnim()
	{
		if (m_HoverImageSequence != null && m_HoverImageSequence.active)
		{
			m_HoverImageSequence.Play();
		}
		if (m_HoverImage2ndSequence != null && m_HoverImage2ndSequence.active)
		{
			m_HoverImage2ndSequence.Play();
		}
	}

	private void PauseAllHoverAnim()
	{
		if (m_HoverImageSequence != null && m_HoverImageSequence.active)
		{
			m_HoverImageSequence.Pause();
		}
		if (m_HoverImage2ndSequence != null && m_HoverImage2ndSequence.active)
		{
			m_HoverImage2ndSequence.Pause();
		}
	}

	private void KillAllHoverAnim()
	{
		HelperUtil.KillTween(m_HoverImageSequence);
		HelperUtil.KillTween(m_HoverImage2ndSequence);
	}

	private void FadeHoverImage(float alpha, float time)
	{
		HelperUtil.KillTween(m_FadeHoverImage);
		m_FadeHoverImage = hoverImage.DOFade(alpha, time);
	}

	private void FadeInHoverImage(float time)
	{
		FadeHoverImage(1f, time);
	}

	private void FadeOutHoverImage(float time)
	{
		FadeHoverImage(0f, time);
	}

	public void ClearAndActivateInput()
	{
		if (inputField != null)
		{
			inputField.text = string.Empty;
			ExpandHover();
			ShowInputFieldCaret(show: true);
			inputField.ActivateInputField();
		}
	}
}
