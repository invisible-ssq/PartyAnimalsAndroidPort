using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterListBackground : MonoBehaviour
{
	private Image m_Image;

	private float m_ItemSlideInDuration = 0.4f;

	private Tweener m_Tweener;

	private void Awake()
	{
		m_Image = base.gameObject.GetComponent<Image>();
	}

	private void OnDestroy()
	{
		KillPrevTweener();
	}

	private void KillPrevTweener()
	{
		HelperUtil.KillTween(m_Tweener);
	}

	public void SlideIn()
	{
		KillPrevTweener();
		m_Tweener = m_Image.DOFade(1f, m_ItemSlideInDuration);
	}

	public void SlideOut()
	{
		KillPrevTweener();
		m_Tweener = m_Image.DOFade(0f, m_ItemSlideInDuration).OnComplete(delegate
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		});
	}
}
