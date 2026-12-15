using System;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class PauseMenu3DItem : SbBehaviour
{
	public static Action<bool> onPressedPauseMenu3DItemChanged;

	public RectTransform hoverRectTransform;

	public RectTransform arrowRectTransform;

	private Graphic m_Graphic;

	public bool isPressing => m_SpriteButton.isPressing;

	protected override void Awake()
	{
		base.Awake();
		m_Graphic = GetComponent<Graphic>();
		onPressedPauseMenu3DItemChanged = (Action<bool>)Delegate.Combine(onPressedPauseMenu3DItemChanged, new Action<bool>(OnPressedPauseMenu3DItemChanged));
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		if (onPressedPauseMenu3DItemChanged != null)
		{
			onPressedPauseMenu3DItemChanged(obj: true);
		}
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		if (onPressedPauseMenu3DItemChanged != null)
		{
			onPressedPauseMenu3DItemChanged(obj: false);
		}
	}

	private void OnPressedPauseMenu3DItemChanged(bool isDown)
	{
		if (isDown)
		{
			if (!isPressing)
			{
				AllowRaycastTarget(allow: false);
			}
		}
		else
		{
			AllowRaycastTarget(allow: true);
		}
	}

	public void AllowRaycastTarget(bool allow)
	{
		m_Graphic.raycastTarget = allow;
	}
}
