using DG.Tweening;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class GameModeTypeItem : SbBehaviour
{
	public Image background;

	public Image backgroundMode;

	public Localize modeLocalize;

	public Vector3 selfScale = new Vector3(1.3f, 1.3f, 1f);

	public Vector3 textScale = new Vector3(1.2f, 1.2f, 1f);

	public Graphic soloGraphic;

	public Graphic lineGraphic;

	public Graphic teamGraphic;

	public Graphic allModeGraphic;

	private Transform m_SelfTransform;

	private Transform m_TextTransform;

	private Tween m_SellScaleTween;

	private Tween m_TextScaleTween;

	private Vector3 m_SelfOriScale = Vector3.one;

	private Vector3 m_TextOriScale = Vector3.one;

	private float m_ScaleTweenTime = 0.3f;

	public GlobalVariables.GameMode gameMode { get; set; }

	public SetModeAndMapsRoot setModeAndMapsRoot { get; set; }

	protected override void Awake()
	{
		base.Awake();
		m_SelfTransform = GetComponent<Transform>();
		m_TextTransform = modeLocalize.GetComponent<Transform>();
		m_SelfOriScale = m_SelfTransform.localScale;
		m_TextOriScale = m_TextTransform.localScale;
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (setModeAndMapsRoot != null)
		{
			setModeAndMapsRoot.GameModeSetDone(gameMode);
		}
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		HelperUtil.KillTween(m_SellScaleTween);
		m_SellScaleTween = m_SelfTransform.DOScale(selfScale, m_ScaleTweenTime);
		HelperUtil.KillTween(m_TextScaleTween);
		m_TextScaleTween = m_TextTransform.DOScale(textScale, m_ScaleTweenTime);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_SellScaleTween);
		m_SellScaleTween = m_SelfTransform.DOScale(m_SelfOriScale, m_ScaleTweenTime);
		HelperUtil.KillTween(m_TextScaleTween);
		m_TextScaleTween = m_TextTransform.DOScale(m_TextOriScale, m_ScaleTweenTime);
	}
}
