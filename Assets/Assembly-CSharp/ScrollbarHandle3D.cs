using System;
using System.Collections.Generic;
using Ui;
using UnityEngine;
using UnityEngine.UI;

public class ScrollbarHandle3D : MonoBehaviour
{
	public HeoScrollbar heoScrollbar;

	public Color normalColor;

	public Color pressedColor;

	public RectTransform parentRect;

	private Vector3 m_OriginHandle3DScale;

	public float handle3DRadio = 722f;

	public float shadowRadio = 1f;

	public RectTransform shadowTrans;

	public RoomItemDataSupplier roomItemDataSupplier;

	public List<MeshRenderer> scrollbarMeshes;

	private Vector2 m_OriShadowSize;

	private float m_shadowRadioOffset = 0.0032f;

	private SpriteButton m_SpriteButton;

	public Image shadowImage { get; set; }

	private void Awake()
	{
		parentRect = base.transform.parent.transform as RectTransform;
		m_OriginHandle3DScale = base.transform.localScale;
		m_OriShadowSize = shadowTrans.sizeDelta;
		shadowImage = shadowTrans.GetComponent<Image>();
		m_SpriteButton = base.transform.parent.GetComponent<SpriteButton>();
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonDown = (Action<bool>)Delegate.Combine(spriteButton.onButtonDown, new Action<bool>(ScrollbarHandlePress));
		SpriteButton spriteButton2 = m_SpriteButton;
		spriteButton2.onButtonUp = (Action<bool>)Delegate.Combine(spriteButton2.onButtonUp, new Action<bool>(ScrollbarHandleRelease));
	}

	private void ScrollbarHandleRelease(bool obj)
	{
		heoScrollbar.ScrollbarRelease();
	}

	private void ScrollbarHandlePress(bool obj)
	{
		heoScrollbar.ScrollbarPress();
	}

	private void Update()
	{
		base.transform.localScale = new Vector3(m_OriginHandle3DScale.x, parentRect.rect.height * handle3DRadio, m_OriginHandle3DScale.z);
		shadowTrans.sizeDelta = new Vector2(m_OriShadowSize.x, parentRect.rect.height * (shadowRadio + (float)roomItemDataSupplier.GetItemNum() * m_shadowRadioOffset));
	}
}
