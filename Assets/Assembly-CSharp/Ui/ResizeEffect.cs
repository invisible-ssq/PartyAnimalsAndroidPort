using DG.Tweening;
using UnityEngine;

namespace Ui;

public class ResizeEffect : MonoBehaviour
{
	public enum SizeDirection
	{
		TopLeft,
		TopMiddle,
		TopRight,
		MiddleLeft,
		Center,
		MiddleRight,
		BottomLeft,
		BottomMiddle,
		BottomRight
	}

	public Vector2 sizeOffset = new Vector2(0f, -4f);

	public SizeDirection sizeDirection = SizeDirection.TopMiddle;

	public float tweenTime = 0.2f;

	private RectTransform m_RectTransform;

	private Vector2 m_OriSize;

	private Tween m_ResizeTween;

	public Vector2 oriSize
	{
		get
		{
			return m_OriSize;
		}
		set
		{
			if (m_OriSize != value)
			{
				m_OriSize = value;
			}
		}
	}

	private void Awake()
	{
		m_RectTransform = GetComponent<RectTransform>();
		oriSize = m_RectTransform.sizeDelta;
		switch (sizeDirection)
		{
		case SizeDirection.TopLeft:
			break;
		case SizeDirection.TopMiddle:
			m_RectTransform.pivot = new Vector2(0.5f, 0f);
			break;
		case SizeDirection.TopRight:
			break;
		case SizeDirection.MiddleLeft:
			break;
		case SizeDirection.Center:
			break;
		case SizeDirection.MiddleRight:
			break;
		case SizeDirection.BottomLeft:
			break;
		case SizeDirection.BottomMiddle:
			break;
		case SizeDirection.BottomRight:
			break;
		}
	}

	public void ChangeSize()
	{
		HelperUtil.KillTween(m_ResizeTween);
		m_ResizeTween = m_RectTransform.DOSizeDelta(oriSize + sizeOffset, tweenTime);
	}

	public void BackOriSize()
	{
		HelperUtil.KillTween(m_ResizeTween);
		m_ResizeTween = m_RectTransform.DOSizeDelta(oriSize, tweenTime);
	}
}
