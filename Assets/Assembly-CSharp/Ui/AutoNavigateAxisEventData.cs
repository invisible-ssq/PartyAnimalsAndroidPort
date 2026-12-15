using UnityEngine.EventSystems;

namespace Ui;

public class AutoNavigateAxisEventData : AxisEventData
{
	public bool needSelectedSound;

	public AutoNavigateAxisEventData(EventSystem eventSystem)
		: base(eventSystem)
	{
	}

	public override void Reset()
	{
		base.Reset();
		needSelectedSound = false;
	}
}
