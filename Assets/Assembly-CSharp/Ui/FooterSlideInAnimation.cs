using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Ui;

public class FooterSlideInAnimation : MonoBehaviour
{
	public float delay;

	public float slideInTime;

	public float slideInPosY;

	private IEnumerator Start()
	{
		yield return null;
		RectTransform rt = base.transform as RectTransform;
		rt.DOAnchorPosY(slideInPosY, slideInTime).SetDelay(delay);
	}
}
