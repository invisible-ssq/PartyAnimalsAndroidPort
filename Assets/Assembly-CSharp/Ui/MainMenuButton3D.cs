using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class MainMenuButton3D : SbBehaviour, DefaultSelectable.IAutoNavigateRemovedCallbacks
{
	public float hoverDelay = 0.1f;

	public float bounceTime = 0.25f;

	public float bounceDistance = 0.25f;

	public MeshRenderer normalMeshRenderer;

	public MeshRenderer hoverMeshRenderer;

	public Image m_HoverImage;

	public Text m_HoverText;

	public float pressedPositionZ;

	public Color buttonPanelHoverColor;

	public Color buttonPanelPressedColor;

	public bool needWanValidCheck;

	public float hoverMeshFadeInPositionZ;

	public float hoverMeshFadeOutPositionZ;

	public float animationTime;

	private float m_ClickInterval = 0.2f;

	private Graphic m_ButtonImage;

	private float m_OriginZ;

	private float m_HoverImagePosX;

	private Tweener m_HoverImageTweener;

	private Tweener m_NormalMeshTweener;

	private Sequence m_HoverMeshHoverSequence;

	private Sequence m_HoverMeshPressedSequence;

	public static Action<bool> onMainMenuButtonPressChanged;

	private Coroutine m_AnimCoroutine;

	private const string kAutoNavigatePanelName = "MainMenu3D";

	public bool isInInterval { get; set; }

	public bool isPressing => m_SpriteButton.isPressing;

	protected override void Awake()
	{
		base.Awake();
		onMainMenuButtonPressChanged = (Action<bool>)Delegate.Combine(onMainMenuButtonPressChanged, new Action<bool>(OnMainMenuButtonPressChanged));
		DefaultSelectable.AddAutoNavigateRemovedCallback(this);
		if (m_HoverImage != null)
		{
			m_HoverImagePosX = m_HoverImage.transform.localPosition.x;
		}
		m_OriginZ = base.transform.localPosition.z;
		m_ButtonImage = GetComponent<Graphic>();
	}

	private void OnMainMenuButtonPressChanged(bool isDown)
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

	private void OnEnable()
	{
		FadeOutHoverMeshInstantly();
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_HoverImageTweener);
		HelperUtil.KillTween(m_NormalMeshTweener);
		HelperUtil.KillTween(m_HoverMeshHoverSequence);
		HelperUtil.KillTween(m_HoverMeshPressedSequence);
		DefaultSelectable.RemoveAutoNavigateRemovedCallback(this);
	}

	public IEnumerator ButtonClickInterval()
	{
		yield return new WaitForSeconds(m_ClickInterval);
		isInInterval = false;
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		if (isPressing)
		{
			HoverPressDownAnim();
		}
		else
		{
			m_AnimCoroutine = StartCoroutine(OnButtonEnteredAnim());
		}
	}

	private IEnumerator OnButtonEnteredAnim()
	{
		yield return new WaitForSeconds(hoverDelay);
		FadeInHoverMesh();
		StartIndicatorBounceAnimate();
	}

	protected override void OnButtonExited(bool isSelected)
	{
		if (!GetSelected())
		{
			if (m_AnimCoroutine != null)
			{
				StopCoroutine(m_AnimCoroutine);
			}
			base.OnButtonExited(isSelected);
			if (isPressing)
			{
				HoverPressUpAnim();
				return;
			}
			FadeOutHoverMesh();
			EndIndicatorBounceAnimate();
		}
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		if (m_SpriteButton.isHovering)
		{
			HoverPressUpAnim();
		}
		else
		{
			FadeOutHoverMesh();
			EndIndicatorBounceAnimate();
		}
		if (onMainMenuButtonPressChanged != null)
		{
			onMainMenuButtonPressChanged(obj: false);
		}
		SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(SingletonMonoBehaviour<MenuUiRoot>.singleton.EnableRaycasterDelay());
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		HoverPressDownAnim();
		if (onMainMenuButtonPressChanged != null)
		{
			onMainMenuButtonPressChanged(obj: true);
		}
	}

	public void TweenNormalMesh(float alpha, float time = 0f)
	{
		Debug.LogFormat("[MainMenuButton3D] TweenNormalMesh alpha:{0}, name:{1}", alpha, base.gameObject.name);
		if (!(normalMeshRenderer == null))
		{
			HelperUtil.KillTween(m_NormalMeshTweener);
			if (time > 0f)
			{
				Material material = normalMeshRenderer.material;
				m_NormalMeshTweener = material.DOFade(alpha, time);
			}
			else
			{
				Color color = normalMeshRenderer.material.color;
				normalMeshRenderer.material.color = new Color(color.r, color.g, color.b, alpha);
			}
		}
	}

	private void FadeInHoverMesh()
	{
		TweenHoverMesh(1f, hoverMeshFadeInPositionZ, animationTime);
	}

	private void FadeOutHoverMesh()
	{
		TweenHoverMesh(0f, hoverMeshFadeOutPositionZ, animationTime);
	}

	private void FadeOutHoverMeshInstantly()
	{
		TweenHoverMesh(0f, hoverMeshFadeOutPositionZ);
	}

	private void TweenHoverMesh(float alpha, float positionZ, float time = 0f)
	{
		if (hoverMeshRenderer == null)
		{
			return;
		}
		HelperUtil.KillTween(m_HoverMeshHoverSequence);
		if (time > 0f)
		{
			m_HoverMeshHoverSequence = DOTween.Sequence();
			if (m_HoverImage != null)
			{
				m_HoverMeshHoverSequence.Join(m_HoverImage.DOFade(alpha, time / 2f));
			}
			if (m_HoverText != null)
			{
				m_HoverMeshHoverSequence.Join(m_HoverText.DOFade(alpha, time / 2f));
			}
			Material material = hoverMeshRenderer.material;
			if (material != null)
			{
				m_HoverMeshHoverSequence.Join(material.DOFade(alpha, time / 2f));
			}
			m_HoverMeshHoverSequence.Join(hoverMeshRenderer.transform.parent.DOLocalMoveZ(positionZ, time).SetEase(Ease.OutBack));
			return;
		}
		Color color = new Color(1f, 1f, 1f);
		if (m_HoverImage != null)
		{
			color = m_HoverImage.color;
			m_HoverImage.color = new Color(color.r, color.g, color.b, alpha);
		}
		if (m_HoverText != null)
		{
			color = m_HoverText.color;
			m_HoverText.color = new Color(color.r, color.g, color.b, alpha);
		}
		color = hoverMeshRenderer.material.color;
		hoverMeshRenderer.material.color = new Color(color.r, color.g, color.b, alpha);
		Transform parent = hoverMeshRenderer.transform.parent;
		parent.localPosition = new Vector3(parent.localPosition.x, parent.localPosition.y, positionZ);
	}

	private void StartIndicatorBounceAnimate()
	{
		if (m_HoverImage != null)
		{
			HelperUtil.KillTween(m_HoverImageTweener);
			m_HoverImageTweener = m_HoverImage.transform.DOLocalMoveX(m_HoverImagePosX + bounceDistance, bounceTime).SetEase(Ease.OutQuint);
		}
	}

	private void EndIndicatorBounceAnimate()
	{
		HelperUtil.KillTween(m_HoverImageTweener);
		if (m_HoverImage != null)
		{
			m_HoverImageTweener = m_HoverImage.transform.DOLocalMoveX(m_HoverImagePosX, bounceTime / 2f).SetEase(Ease.InOutSine);
		}
	}

	private void HoverPressAnim(float positionZ, Color color)
	{
		HelperUtil.KillTween(m_HoverMeshPressedSequence);
		m_HoverMeshPressedSequence = DOTween.Sequence();
		m_HoverMeshPressedSequence.Append(base.transform.DOLocalMoveZ(positionZ, animationTime / 2f));
		if (hoverMeshRenderer != null)
		{
			m_HoverMeshPressedSequence.Join(hoverMeshRenderer.material.DOColor(color, animationTime / 2f));
		}
	}

	private void HoverPressDownAnim()
	{
		HoverPressAnim(pressedPositionZ, buttonPanelPressedColor);
	}

	private void HoverPressUpAnim()
	{
		HoverPressAnim(m_OriginZ, buttonPanelHoverColor);
	}

	public void AllowRaycastTarget(bool allow)
	{
		m_ButtonImage.raycastTarget = allow;
	}

	void DefaultSelectable.IAutoNavigateRemovedCallbacks.OnAutoNavigateRemoved()
	{
		AutoNavigatePanel currentAutoNavigate = DefaultSelectable.GetCurrentAutoNavigate();
		if ((currentAutoNavigate == null || (currentAutoNavigate != null && currentAutoNavigate.name == "MainMenu3D")) && GetSelected())
		{
			SetSelected(selected: false);
			if (SingletonMonoBehaviour<GamepadManager>.singleton != null && SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse())
			{
				FadeOutHoverMesh();
				EndIndicatorBounceAnimate();
			}
		}
	}
}
