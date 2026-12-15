using SystemConfig;
using Character;
using DG.Tweening;
using UnityEngine;

namespace Ui;

public class CharacterReadyToPlayUiItem : MonoBehaviour, MainController.IReadyToPlayChangedCallbacks
{
	public float xOffset;

	public float yOffsetNameEnabled = 2.2f;

	public float yOffsetNameDisabled = 2.06f;

	public float zOffset;

	private MainController m_MainController;

	private Tweener m_ScaleTweener;

	private float m_AnimationTime = 0.15f;

	private void Update()
	{
		if (!(m_MainController == null))
		{
			float num = (AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames ? yOffsetNameEnabled : yOffsetNameDisabled);
			Transform skinHipTransform = m_MainController.skinHipTransform;
			if (skinHipTransform != null)
			{
				base.transform.position = skinHipTransform.position + skinHipTransform.forward * zOffset + skinHipTransform.right * xOffset + skinHipTransform.up * num;
			}
			base.transform.LookAt(SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera.transform);
		}
	}

	private void OnDestroy()
	{
		SetMainController(null);
		HelperUtil.KillTween(m_ScaleTweener);
	}

	public void SetMainController(MainController mainController)
	{
		if (m_MainController != mainController)
		{
			if (m_MainController != null)
			{
				m_MainController.RemoveReadyToPlayChangedCallback(this);
			}
			m_MainController = mainController;
			if (m_MainController != null)
			{
				m_MainController.AddReadyToPlayChangedCallback(this);
			}
			UpdateIconStatus();
		}
	}

	private void UpdateIconStatus()
	{
		if (m_MainController != null && m_MainController.readyToPlay)
		{
			ScaleUpAnim();
		}
		else
		{
			ScaleDownAnim();
		}
	}

	private void ScaleAnim(Vector3 scale)
	{
		HelperUtil.KillTween(m_ScaleTweener);
		m_ScaleTweener = base.transform.DOScale(scale, m_AnimationTime);
	}

	private void ScaleUpAnim()
	{
		ScaleAnim(Vector3.one);
	}

	private void ScaleDownAnim()
	{
		ScaleAnim(Vector3.zero);
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		UpdateIconStatus();
	}
}
