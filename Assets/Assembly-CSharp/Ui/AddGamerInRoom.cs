using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AddGamerInRoom : Button3DAnimation
{
	public bool isObserver = false;

	public bool isAi = false;

	public bool isTeam2 = false;

	public Color normalUiIconColor;

	public Color diableUiIconColor;

	public Image icon;

	public Color normalUiTextColor;

	public Color diableUiTextColor;

	public Text text;

	public float shadowDisableAlpha;

	public float disabledScaleZ;

	private Sequence m_DisableSequence;

	private Sequence m_Fade;

	private bool m_IsDisabled;

	public Image raycastTargetImage { get; set; }

	public CustomEventEmitter customEventEmitter { get; set; }

	public bool isDisabled
	{
		get
		{
			return m_IsDisabled;
		}
		set
		{
			if (m_IsDisabled != value)
			{
				m_IsDisabled = value;
				Disable(m_IsDisabled);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		raycastTargetImage = GetComponent<Image>();
		customEventEmitter = GetComponent<CustomEventEmitter>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_DisableSequence);
		HelperUtil.KillTween(m_Fade);
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner && isAi)
		{
			return;
		}
		if (isObserver)
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator)
			{
				isDisabled = true;
			}
			else
			{
				isDisabled = false;
			}
		}
		else if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
		{
			if (!isTeam2)
			{
				if (SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam1)
				{
					isDisabled = true;
				}
				else
				{
					isDisabled = false;
				}
			}
			else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam2)
			{
				isDisabled = true;
			}
			else
			{
				isDisabled = false;
			}
		}
		else if (SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNum >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxCharacterNum)
		{
			isDisabled = true;
		}
		else
		{
			isDisabled = false;
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNum)
		{
			return;
		}
		bool flag = true;
		if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType) && isTeam2)
		{
			flag = false;
		}
		if (isAi)
		{
			if (flag)
			{
				SingletonMonoBehaviour<OfflineManager>.singleton.CreateNewAiGamerInfo(1);
			}
			else
			{
				SingletonMonoBehaviour<OfflineManager>.singleton.CreateNewAiGamerInfo(2);
			}
		}
	}

	public override void Disable(bool disabled)
	{
		base.Disable(disabled);
		m_SpriteButton.isHovering = false;
		m_SpriteButton.isPressing = false;
		HelperUtil.KillTween(m_DisableSequence);
		m_DisableSequence = DOTween.Sequence();
		NarrowHoverMesh(0f);
		if (disabled)
		{
			PressUpAnim(null, 0f);
			KillAllHoverAnim();
			NarrowHoverMesh(0f);
			FadeInHoverMesh(0f);
			m_DisableSequence.Append(icon.DOColor(diableUiIconColor, 0f));
			m_DisableSequence.Join(base.transform.DOScaleZ(disabledScaleZ, 0f));
			if (m_ShadowImage != null)
			{
				m_DisableSequence.Join(m_ShadowImage.DOFade(shadowDisableAlpha, 0f));
			}
			if (m_ShadowMesh != null)
			{
				m_DisableSequence.Join(m_ShadowMesh.material.DOFade(shadowDisableAlpha, 0f));
			}
			if (text != null)
			{
				m_DisableSequence.Join(text.DOColor(diableUiTextColor, 0f));
			}
			FadeOutHoverMesh(0f);
		}
		else
		{
			m_DisableSequence.Append(icon.DOColor(normalUiIconColor, 0.3f));
			m_DisableSequence.Join(base.transform.DOScaleZ(1f, 0.15f));
			if (m_ShadowImage != null)
			{
				m_DisableSequence.Join(m_ShadowImage.DOFade(shadowNormalAlpha, 0.3f));
			}
			if (m_ShadowMesh != null)
			{
				m_DisableSequence.Join(m_ShadowMesh.material.DOFade(shadowNormalAlpha, 0.3f));
			}
			if (text != null)
			{
				m_DisableSequence.Join(text.DOColor(normalUiTextColor, 0.3f));
			}
			FadeInHoverMesh(0.3f);
		}
	}

	public void Fade(float alpha, float time)
	{
		HelperUtil.KillTween(m_Fade);
		m_Fade = DOTween.Sequence();
		m_Fade.Append(mesh.material.DOFade(alpha, time));
		m_Fade.Join(m_ShadowMesh.material.DOFade(alpha, time));
		m_Fade.Join(m_HoverMeshLeft.material.DOFade(alpha, time));
		m_Fade.Join(m_HoverMeshMiddle.material.DOFade(alpha, time));
		m_Fade.Join(m_HoverMeshRight.material.DOFade(alpha, time));
		NarrowHoverMesh(time);
	}

	public void EnableRaycastTarget()
	{
		raycastTargetImage.raycastTarget = true;
	}

	public void DisableRaycastTarget()
	{
		raycastTargetImage.raycastTarget = false;
	}
}
