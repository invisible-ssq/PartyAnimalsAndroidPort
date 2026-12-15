using System;
using System.Collections.Generic;
using DG.Tweening;
using Ui;
using UnityEngine;
using UnityEngine.UI;

public class RoomFilterMenu : MonoBehaviour, NotificationManager.IFriendInvitationAcceptCallbacks
{
	public class RoomFilter
	{
		public bool isFullMemeber = true;

		public bool inGaming = true;

		public bool isPrivate = true;

		public HashSet<GlobalVariables.GameModeType> gameModes = new HashSet<GlobalVariables.GameModeType>();

		public RoomFilter()
		{
			gameModes.Add(GlobalVariables.GameModeType.DeathMatchSolo);
			gameModes.Add(GlobalVariables.GameModeType.DeathMatchTeamMode);
			gameModes.Add(GlobalVariables.GameModeType.CaptureTheFlagTeamMode);
			gameModes.Add(GlobalVariables.GameModeType.RoundBaseSolo);
			gameModes.Add(GlobalVariables.GameModeType.RandomSolo);
			gameModes.Add(GlobalVariables.GameModeType.RandomTeam);
		}

		public void CloneValues(RoomFilter roomFilter)
		{
			isFullMemeber = roomFilter.isFullMemeber;
			inGaming = roomFilter.inGaming;
			isPrivate = roomFilter.isPrivate;
			gameModes.Clear();
			foreach (GlobalVariables.GameModeType gameMode in roomFilter.gameModes)
			{
				gameModes.Add(gameMode);
			}
		}

		public bool IsSameAs(RoomFilter roomFilter)
		{
			if (isFullMemeber != roomFilter.isFullMemeber)
			{
				return false;
			}
			if (inGaming != roomFilter.inGaming)
			{
				return false;
			}
			if (isPrivate != roomFilter.isPrivate)
			{
				return false;
			}
			if (gameModes.Count != roomFilter.gameModes.Count)
			{
				return false;
			}
			foreach (GlobalVariables.GameModeType gameMode in gameModes)
			{
				if (!roomFilter.gameModes.Contains(gameMode))
				{
					return false;
				}
			}
			return true;
		}
	}

	public AnimationCurve fadeInCurve;

	public AnimationCurve fadeOutCurve;

	public float fadeInPositionY;

	public float fadeOutPositionY;

	public float animationTime;

	[HideInInspector]
	public Transform filterMenuButton;

	[HideInInspector]
	public int filterMenuSiblingIndex;

	[HideInInspector]
	public Transform orginParent;

	[HideInInspector]
	public GameObject filterMenuMask;

	[HideInInspector]
	public FilterMenu3D filterMenu3D;

	public SpriteButton isFullMemeber;

	public SpriteButton inGaming;

	public SpriteButton isPrivate;

	public SpriteButton deathMatch;

	public SpriteButton captureTheFlag;

	public SpriteButton roundBase;

	public SpriteButton random;

	public List<MeshRenderer> meshList;

	public List<MeshRenderer> hoverAndShadowList;

	private Sequence m_Sequence;

	public RoomFilter filterInfo;

	public OnlineMenu onlineMenu { get; set; }

	private void Awake()
	{
		SpriteButton spriteButton = isFullMemeber;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnIsFullMemberSelected));
		SpriteButton spriteButton2 = inGaming;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnInGamingSelected));
		SpriteButton spriteButton3 = isPrivate;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnIsPrivateSelected));
		SpriteButton spriteButton4 = deathMatch;
		spriteButton4.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton4.onButtonClicked, new Action<bool>(OnDeathMatchSelected));
		SpriteButton spriteButton5 = captureTheFlag;
		spriteButton5.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton5.onButtonClicked, new Action<bool>(OnCaptureTheFlagSelected));
		SpriteButton spriteButton6 = roundBase;
		spriteButton6.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton6.onButtonClicked, new Action<bool>(OnRoundBaseSelected));
		SpriteButton spriteButton7 = random;
		spriteButton7.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton7.onButtonClicked, new Action<bool>(OnRandomSelected));
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDownSelected = (Action<bool>)Delegate.Combine(backEventListener.onBackButtonDownSelected, new Action<bool>(OnCancelClicked));
		backEventListener.iconDescription = "Hint/Back";
		if (filterInfo == null)
		{
			filterInfo = new RoomFilter();
		}
		else
		{
			UpdateFilterSpriteButtonsStatus(filterInfo);
		}
		SingletonMonoBehaviour<NotificationManager>.singleton.AddFriendInvitationAcceptCallback(this);
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Sequence);
		if (SingletonMonoBehaviour<NotificationManager>.singleton != null)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.RemoveFriendInvitationAcceptCallback(this);
		}
	}

	private void OnIsFullMemberSelected(bool isSelected)
	{
		filterInfo.isFullMemeber = isSelected;
		Apply();
	}

	private void OnInGamingSelected(bool isSelected)
	{
		filterInfo.inGaming = isSelected;
		Apply();
	}

	private void OnIsPrivateSelected(bool isSelected)
	{
		filterInfo.isPrivate = isSelected;
		Apply();
	}

	private void OnDeathMatchSelected(bool isSelected)
	{
		if (isSelected)
		{
			filterInfo.gameModes.Add(GlobalVariables.GameModeType.DeathMatchSolo);
			filterInfo.gameModes.Add(GlobalVariables.GameModeType.DeathMatchTeamMode);
		}
		else
		{
			filterInfo.gameModes.Remove(GlobalVariables.GameModeType.DeathMatchSolo);
			filterInfo.gameModes.Remove(GlobalVariables.GameModeType.DeathMatchTeamMode);
		}
		Apply();
	}

	private void OnCaptureTheFlagSelected(bool isSelected)
	{
		if (isSelected)
		{
			filterInfo.gameModes.Add(GlobalVariables.GameModeType.CaptureTheFlagTeamMode);
		}
		else
		{
			filterInfo.gameModes.Remove(GlobalVariables.GameModeType.CaptureTheFlagTeamMode);
		}
		Apply();
	}

	private void OnRoundBaseSelected(bool isSelected)
	{
		if (isSelected)
		{
			filterInfo.gameModes.Add(GlobalVariables.GameModeType.RoundBaseSolo);
		}
		else
		{
			filterInfo.gameModes.Remove(GlobalVariables.GameModeType.RoundBaseSolo);
		}
		Apply();
	}

	private void OnRandomSelected(bool isSelected)
	{
		if (isSelected)
		{
			filterInfo.gameModes.Add(GlobalVariables.GameModeType.RandomSolo);
			filterInfo.gameModes.Add(GlobalVariables.GameModeType.RandomTeam);
		}
		else
		{
			filterInfo.gameModes.Remove(GlobalVariables.GameModeType.RandomSolo);
			filterInfo.gameModes.Remove(GlobalVariables.GameModeType.RandomTeam);
		}
		Apply();
	}

	private void Apply()
	{
		onlineMenu.roomFilter = filterInfo;
	}

	public void OnCancelClicked(bool isSelected)
	{
		filterMenu3D.SetNeedHoverSound(isNeed: false);
		filterMenuButton.SetParent(orginParent);
		filterMenuButton.SetSiblingIndex(filterMenuSiblingIndex);
		filterMenuButton.localPosition = Vector3.zero;
		FadeOutFilterMenu(0f, animationTime, DestoryFilterMenu);
	}

	private void DestoryFilterMenu()
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(filterMenuMask);
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	public void UpdateFilterSpriteButtonsStatus(RoomFilter info)
	{
		isFullMemeber.SetIsSelected(info.isFullMemeber);
		inGaming.SetIsSelected(info.inGaming);
		isPrivate.SetIsSelected(info.isPrivate);
		deathMatch.SetIsSelected(info.gameModes.Contains(GlobalVariables.GameModeType.DeathMatchSolo) && info.gameModes.Contains(GlobalVariables.GameModeType.DeathMatchTeamMode));
		captureTheFlag.SetIsSelected(info.gameModes.Contains(GlobalVariables.GameModeType.CaptureTheFlagTeamMode));
		roundBase.SetIsSelected(info.gameModes.Contains(GlobalVariables.GameModeType.RoundBaseSolo));
		random.SetIsSelected(info.gameModes.Contains(GlobalVariables.GameModeType.RandomSolo) && info.gameModes.Contains(GlobalVariables.GameModeType.RandomTeam));
	}

	public void UpdateFilterCheckImagesStatus()
	{
		isFullMemeber.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
		inGaming.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
		isPrivate.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
		deathMatch.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
		captureTheFlag.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
		roundBase.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
		random.GetComponent<FilterItem3D>().UpdateCheckImageStatus();
	}

	public void FadeInFilterMenu(float alpha, float maskAlpha, float animationTime, Action action = null)
	{
		CanvasGroup component = GetComponent<CanvasGroup>();
		if (!(animationTime > 0f))
		{
			return;
		}
		BlockSpriteButtonRayCast(block: true);
		HelperUtil.KillTween(m_Sequence);
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append(component.DOFade(alpha, animationTime * 0.6f));
		m_Sequence.Join((base.transform as RectTransform).DOLocalMoveY(fadeInPositionY, animationTime).SetEase(fadeInCurve));
		for (int i = 0; i < meshList.Count; i++)
		{
			MeshRenderer meshRenderer = meshList[i];
			m_Sequence.Join(meshRenderer.material.DOFade(alpha, animationTime * 0.6f));
		}
		Image component2 = filterMenuMask.GetComponent<Image>();
		Image backButtonMask = filterMenuMask.GetComponent<FilterMenuMask>().backButtonMask;
		m_Sequence.Join(component2.DOFade(maskAlpha, animationTime * 0.6f));
		m_Sequence.Join(backButtonMask.DOFade(maskAlpha, animationTime * 0.6f));
		for (int j = 0; j < hoverAndShadowList.Count; j++)
		{
			MeshRenderer meshRenderer2 = hoverAndShadowList[j];
			m_Sequence.Insert(animationTime * 0.5f, meshRenderer2.material.DOFade(alpha, animationTime * 0.5f));
		}
		m_Sequence.OnComplete(delegate
		{
			BlockSpriteButtonRayCast(block: false);
			filterMenu3D.SetNeedHoverSound(isNeed: true);
			if (action != null)
			{
				action();
			}
		});
	}

	public void FadeOutFilterMenu(float alpha, float animationTime, Action action = null)
	{
		animationTime *= 0.6f;
		CanvasGroup component = GetComponent<CanvasGroup>();
		if (!(animationTime > 0f))
		{
			return;
		}
		BlockSpriteButtonRayCast(block: true);
		HelperUtil.KillTween(m_Sequence);
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append((base.transform as RectTransform).DOLocalMoveY(fadeOutPositionY, animationTime).SetEase(fadeOutCurve));
		m_Sequence.Insert(animationTime * 0.6f, component.DOFade(alpha, animationTime * 0.4f));
		for (int i = 0; i < meshList.Count; i++)
		{
			MeshRenderer meshRenderer = meshList[i];
			m_Sequence.Insert(animationTime * 0.6f, meshRenderer.material.DOFade(alpha, animationTime * 0.4f));
		}
		for (int j = 0; j < hoverAndShadowList.Count; j++)
		{
			MeshRenderer meshRenderer2 = hoverAndShadowList[j];
			m_Sequence.Insert(animationTime * 0.6f, meshRenderer2.material.DOFade(alpha, animationTime * 0.25f));
		}
		Image component2 = filterMenuMask.GetComponent<Image>();
		Image backButtonMask = filterMenuMask.GetComponent<FilterMenuMask>().backButtonMask;
		m_Sequence.Insert(animationTime * 0.6f, component2.DOFade(0f, animationTime * 0.4f));
		m_Sequence.Insert(animationTime * 0.6f, backButtonMask.DOFade(0f, animationTime * 0.4f));
		m_Sequence.OnComplete(delegate
		{
			BlockSpriteButtonRayCast(block: false);
			filterMenu3D.SetNeedHoverSound(isNeed: true);
			if (action != null)
			{
				action();
			}
		});
	}

	public void FadeFilterMenuInstant(float alpha)
	{
		CanvasGroup component = GetComponent<CanvasGroup>();
		component.alpha = alpha;
	}

	private void BlockSpriteButtonRayCast(bool block)
	{
		isFullMemeber.GetComponent<Image>().raycastTarget = !block;
		inGaming.GetComponent<Image>().raycastTarget = !block;
		isPrivate.GetComponent<Image>().raycastTarget = !block;
		deathMatch.GetComponent<Image>().raycastTarget = !block;
		captureTheFlag.GetComponent<Image>().raycastTarget = !block;
		roundBase.GetComponent<Image>().raycastTarget = !block;
		random.GetComponent<Image>().raycastTarget = !block;
	}

	void NotificationManager.IFriendInvitationAcceptCallbacks.OnFriendInvitationAccept()
	{
		OnCancelClicked(isSelected: true);
	}
}
