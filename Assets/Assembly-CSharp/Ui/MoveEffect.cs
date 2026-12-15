using DG.Tweening;
using UnityEngine;

namespace Ui;

public class MoveEffect : MonoBehaviour, SpriteButton.IStateChangedCallbacks
{
	[Header("Tween time")]
	public float tweenTimeToNormal = 0.15f;

	public float tweenTimeToHover = 0.15f;

	public float tweenTimeToPressed = 0.15f;

	public float tweenTimeToExit = 0.15f;

	[Header("Tween position offset")]
	public Vector3 posOffsetToHover = Vector3.zero;

	public Vector3 posOffsetToPressed = new Vector3(0f, -4f, 0f);

	public Vector3 posOffsetToExit = Vector3.zero;

	[Header("Tween ease")]
	public Ease tweenEaseToNormal = Ease.InOutQuad;

	public Ease tweenEaseToHover = Ease.InOutQuad;

	public Ease tweenEaseToPressed = Ease.InOutQuad;

	public Ease tweenEaseToExit = Ease.InOutQuad;

	private RectTransform m_RectTransform;

	private Vector3 m_OriPosition;

	private Tween m_Tween;

	private void Awake()
	{
		m_RectTransform = GetComponent<RectTransform>();
		m_OriPosition = m_RectTransform.anchoredPosition;
		SpriteButton component = GetComponent<SpriteButton>();
		component.AddStateChangedCallback(this);
	}

	private void TweenPosTo(Vector3 desPos, float tweenTime, Ease tweenEase)
	{
		if (m_RectTransform.anchoredPosition3D != desPos)
		{
			HelperUtil.KillTween(m_Tween);
			m_Tween = m_RectTransform.DOAnchorPos3D(desPos, tweenTime).SetEase(tweenEase);
		}
	}

	void SpriteButton.IStateChangedCallbacks.OnStateChanged(SpriteButton.State lastState, SpriteButton.State currentState)
	{
		switch (currentState)
		{
		case SpriteButton.State.Normal:
			TweenPosTo(m_OriPosition, tweenTimeToNormal, tweenEaseToNormal);
			break;
		case SpriteButton.State.Hover:
			TweenPosTo(m_OriPosition + posOffsetToHover, tweenTimeToHover, tweenEaseToHover);
			break;
		case SpriteButton.State.Pressed:
			TweenPosTo(m_OriPosition + posOffsetToPressed, tweenTimeToPressed, tweenEaseToPressed);
			break;
		case SpriteButton.State.Exit:
			TweenPosTo(m_OriPosition + posOffsetToExit, tweenTimeToExit, tweenEaseToExit);
			break;
		}
	}
}
