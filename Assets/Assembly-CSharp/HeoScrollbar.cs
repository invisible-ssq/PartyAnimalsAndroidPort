using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HeoScrollbar : Scrollbar, IEndDragHandler, IEventSystemHandler, IPointerClickHandler
{
	public float tolerancePercent = 0.05f;

	private ScrollViewTemplate m_ScrollView;

	private bool m_IsDragging;

	private int m_RowNum = 0;

	private float m_ContentValue;

	private Coroutine m_DragContentCoroutine;

	private const int kCoroutineFrame = 6;

	private float m_WaitInterval = 0.03f;

	private float m_ScrollbarTolerance;

	private float m_TargetRowNum;

	private Transform m_Handle;

	private float contentValueTolerance = 0f;

	private float m_AnimationTime = 0.15f;

	private List<MeshRenderer> m_HandleMeshes;

	private ScrollbarHandle3D m_ScrollbarHandle3D;

	private Sequence m_FadeSequence;

	private Sequence m_ScrollSequence;

	protected override void Awake()
	{
		base.Awake();
		base.direction = Direction.TopToBottom;
		m_Handle = base.transform.Find("Sliding Area/Handle");
		MeshRenderer component = m_Handle.transform.Find("M_scrollbar_Middle").GetComponent<MeshRenderer>();
		m_HandleMeshes = new List<MeshRenderer>();
		m_HandleMeshes.Add(component);
		m_HandleMeshes.AddRange(component.GetComponentsInChildren<MeshRenderer>());
		m_ScrollbarHandle3D = component.GetComponent<ScrollbarHandle3D>();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_ScrollView == null)
		{
			m_ScrollView = GetComponentInParent<ScrollViewTemplate>();
		}
		m_IsDragging = false;
		m_RowNum = 0;
	}

	protected override void Start()
	{
		base.Start();
		m_ScrollbarTolerance = m_ScrollView.m_ItemCellSize.y / m_ScrollView.Contentrect.rect.height * tolerancePercent;
		m_ScrollbarTolerance = 0f;
	}

	public float GetContentValue()
	{
		return (m_ScrollView.Contentrect.rect.height / 2f + m_ScrollView.Contentrect.anchoredPosition.y) / (m_ScrollView.Contentrect.rect.height - m_ScrollView.scrollbarOffset);
	}

	private new void Update()
	{
		int num = Mathf.CeilToInt((float)m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() / (float)m_ScrollView.m_ItemNumPerRow);
		contentValueTolerance = 0.1f / (float)m_ScrollView.m_ScrollViewDataSupplier.GetItemNum();
		if (m_RowNum != num)
		{
			m_RowNum = num;
			base.size = (float)m_ScrollView.listViewVisibleCount * 1f / (float)m_RowNum;
		}
		if (m_IsDragging || m_DragContentCoroutine != null)
		{
			return;
		}
		float contentValue = GetContentValue();
		m_ContentValue = Mathf.Clamp(contentValue, 0f, 1f);
		if (base.value != m_ContentValue)
		{
			if (Mathf.Abs(base.value - m_ContentValue) < contentValueTolerance)
			{
				base.value = m_ContentValue;
			}
			else
			{
				base.value = Mathf.Lerp(base.value, m_ContentValue, 0.5f);
			}
		}
		float num2 = (float)m_ScrollView.listViewVisibleCount * 1f / (float)m_RowNum;
		if (contentValue < 0f)
		{
			num2 *= Mathf.Max(0.05f, 1f + contentValue);
		}
		else if (contentValue > 1f)
		{
			num2 *= Mathf.Max(0.05f, 2f - contentValue);
		}
		if ((double)Mathf.Abs(1f - base.size / num2) > 0.001)
		{
			base.size = num2;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_FadeSequence);
		HelperUtil.KillTween(m_ScrollSequence);
	}

	private void SetContentValue(float contentValue, bool needSetScrollbar = false)
	{
		m_ContentValue = contentValue;
		m_ScrollView.OnScrollbarDragging(m_ContentValue);
		if (needSetScrollbar)
		{
			base.value = m_ContentValue;
		}
	}

	private IEnumerator DragSetContentValue(float srcValue, float desValue)
	{
		float[] lerpValue = new float[6];
		for (int j = 0; j < 6; j++)
		{
			lerpValue[j] = (float)(5 - j) * srcValue + (float)(j + 1) * desValue;
			lerpValue[j] /= 6f;
		}
		for (int i = 0; i < 5; i++)
		{
			SetContentValue(lerpValue[i]);
			yield return new WaitForSeconds(m_WaitInterval);
		}
		SetContentValue(lerpValue[5]);
		yield return null;
		m_DragContentCoroutine = null;
		m_ScrollView.m_ScrollRect.heoScrollVelocityY = 0f;
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
		m_ScrollView.m_ScrollRect.SuspendContentSequence();
		m_IsDragging = true;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		m_IsDragging = false;
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		if (m_ScrollView.m_ScrollRect.IsAllSequenceAnimationDone())
		{
			m_ContentValue = Mathf.Clamp((m_ScrollView.Contentrect.rect.height / 2f + m_ScrollView.Contentrect.anchoredPosition.y) / (m_ScrollView.Contentrect.rect.height - m_ScrollView.scrollbarOffset), 0f, 1f);
			if (base.value > m_ContentValue)
			{
				m_TargetRowNum = Mathf.Floor(base.value * (float)(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount));
			}
			else
			{
				m_TargetRowNum = Mathf.Ceil(base.value * (float)(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount));
			}
			ScrollToTargetRow(m_TargetRowNum);
		}
	}

	private void ScrollToTargetRow(float targetRowNum)
	{
		float num = ((m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() == m_ScrollView.listViewVisibleCount) ? 0f : (targetRowNum / (float)(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount)));
		if (Mathf.Abs(num - m_ContentValue) > m_ScrollbarTolerance || num == 0f || num == 1f || m_ContentValue == 0f || m_ContentValue == 1f)
		{
			if (m_ContentValue < num)
			{
				m_ScrollView.m_ScrollRect.heoScrollVelocityY = 1f;
			}
			else
			{
				m_ScrollView.m_ScrollRect.heoScrollVelocityY = -1f;
			}
			StopDragCoroutine();
			m_DragContentCoroutine = StartCoroutine(DragSetContentValue(m_ContentValue, num));
		}
	}

	public void StopDragCoroutine()
	{
		if (m_DragContentCoroutine != null)
		{
			StopCoroutine(m_DragContentCoroutine);
			m_DragContentCoroutine = null;
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		m_ScrollView.m_ScrollRect.SuspendContentSequence();
		if (!m_IsDragging)
		{
			bool flag = KMInput.mousePosition.y - RectTransformUtility.WorldToScreenPoint(SingletonMonoBehaviour<MenuUiRoot>.singleton.uiCamera, m_Handle.position).y > 0f;
			float num = m_ScrollView.GetCurrentRowIndex();
			m_ContentValue = Mathf.Clamp((m_ScrollView.Contentrect.rect.height / 2f + m_ScrollView.Contentrect.anchoredPosition.y) / (m_ScrollView.Contentrect.rect.height - m_ScrollView.scrollbarOffset), 0f, 1f);
			num = ((!flag) ? Mathf.Min(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount, num + 1f) : Mathf.Max(0f, num - 1f));
			ScrollToTargetRow(num);
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		ScrollbarPress();
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
		ScrollbarRelease();
	}

	public void ScrollbarPress()
	{
		HelperUtil.KillTween(m_ScrollSequence);
		m_ScrollSequence = DOTween.Sequence();
		for (int i = 0; i < m_HandleMeshes.Count; i++)
		{
			m_ScrollSequence.Join(m_HandleMeshes[i].material.DOColor(m_ScrollbarHandle3D.pressedColor, m_AnimationTime));
		}
	}

	public void ScrollbarRelease()
	{
		HelperUtil.KillTween(m_ScrollSequence);
		m_ScrollSequence = DOTween.Sequence();
		for (int i = 0; i < m_HandleMeshes.Count; i++)
		{
			m_ScrollSequence.Join(m_HandleMeshes[i].material.DOColor(m_ScrollbarHandle3D.normalColor, m_AnimationTime));
		}
	}

	private void Fade(float alpha)
	{
		if (!(SingletonMonoBehaviour<UiAnimationConfig>.singleton == null))
		{
			m_FadeSequence = DOTween.Sequence();
			m_FadeSequence.Append(m_ScrollbarHandle3D.shadowImage.DOFade(alpha, SingletonMonoBehaviour<UiAnimationConfig>.singleton.roomItemFadeTime));
			for (int i = 0; i < m_ScrollbarHandle3D.scrollbarMeshes.Count; i++)
			{
				MeshRenderer meshRenderer = m_ScrollbarHandle3D.scrollbarMeshes[i];
				m_FadeSequence.Join(meshRenderer.material.DOFade(alpha, SingletonMonoBehaviour<UiAnimationConfig>.singleton.roomItemFadeTime));
			}
		}
	}

	public void FadeIn()
	{
		HelperUtil.KillTween(m_FadeSequence);
		Fade(1f);
	}

	public void FadeOut()
	{
		HelperUtil.KillTween(m_FadeSequence);
		Fade(0f);
	}
}
