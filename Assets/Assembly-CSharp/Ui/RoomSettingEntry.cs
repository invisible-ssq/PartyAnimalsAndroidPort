using DG.Tweening;
using UnityEngine;

namespace Ui;

public class RoomSettingEntry : Button3DAnimation, GamerInfoManager.IIsSelfOwnerCallback
{
	private CanvasGroup m_RootCanvasGroup;

	private float m_FadeTime = 0.1f;

	protected override void Awake()
	{
		base.Awake();
		m_RootCanvasGroup = base.gameObject.AddComponent<CanvasGroup>();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner)
		{
			base.gameObject.SetActive(value: true);
			m_RootCanvasGroup.alpha = 1f;
		}
		else
		{
			base.gameObject.SetActive(value: false);
			m_RootCanvasGroup.alpha = 0f;
		}
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddIsSelfOwnerChangeCallback(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveIsSelfOwnerChangeCallback(this);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		RoomSettingRoot roomSettingRoot = SingletonMonoBehaviour<RootCanvas>.singleton.ShowRoomSettingRoot();
	}

	void GamerInfoManager.IIsSelfOwnerCallback.OnIsSelfOwnerChanged(bool isSelfOwner)
	{
		if (isSelfOwner)
		{
			base.gameObject.SetActive(value: true);
			m_RootCanvasGroup.DOFade(1f, m_FadeTime);
			mesh.material.DOFade(1f, m_FadeTime);
			m_HoverMeshLeft.material.DOFade(1f, m_FadeTime);
			m_HoverMeshMiddle.material.DOFade(1f, m_FadeTime);
			m_HoverMeshRight.material.DOFade(1f, m_FadeTime);
		}
		else
		{
			m_RootCanvasGroup.DOFade(0f, m_FadeTime).OnComplete(delegate
			{
				base.gameObject.SetActive(value: false);
			});
			mesh.material.DOFade(0f, m_FadeTime);
			m_HoverMeshLeft.material.DOFade(0f, m_FadeTime);
			m_HoverMeshMiddle.material.DOFade(0f, m_FadeTime);
			m_HoverMeshRight.material.DOFade(0f, m_FadeTime);
		}
	}
}
