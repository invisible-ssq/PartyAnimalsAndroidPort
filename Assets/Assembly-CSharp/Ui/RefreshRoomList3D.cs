using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RefreshRoomList3D : Button3DAnimation
{
	public AnimationCurve animationCurve;

	public RectTransform icon;

	public OnlineMenu onlineMenu;

	public float rotateAnimationTime = 1f;

	private Tweener m_RotateTweener;

	private Image m_Loading;

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_RotateTweener);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		RotateAnim();
		if (onlineMenu.isRefreshingEnd)
		{
			base.OnButtonClicked(isSelected);
			onlineMenu.RefreshRoomList();
		}
	}

	private void RotateAnim()
	{
		if (m_RotateTweener == null || !m_RotateTweener.active || !m_RotateTweener.IsPlaying())
		{
			m_RotateTweener = icon.DOLocalRotate(new Vector3(0f, 0f, -360f), rotateAnimationTime, RotateMode.FastBeyond360).SetEase(animationCurve);
		}
	}
}
