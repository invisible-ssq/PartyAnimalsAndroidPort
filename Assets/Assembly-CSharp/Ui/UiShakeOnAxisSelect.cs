using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class UiShakeOnAxisSelect : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public float duration = 0.5f;

	public float strength = 1f;

	public int vibrato = 10;

	void ISelectHandler.OnSelect(BaseEventData eventData)
	{
		if (eventData is AxisEventData)
		{
			base.transform.DOShakePosition(duration, strength, vibrato);
		}
	}
}
