namespace RayFire;

public class RFSliceEvent
{
	public delegate void EventAction(RayfireBlade blade);

	public static event EventAction GlobalEvent;

	public event EventAction LocalEvent;

	public static void InvokeGlobalEvent(RayfireBlade blade)
	{
		if (RFSliceEvent.GlobalEvent != null)
		{
			RFSliceEvent.GlobalEvent(blade);
		}
	}

	public void InvokeLocalEvent(RayfireBlade blade)
	{
		if (this.LocalEvent != null)
		{
			this.LocalEvent(blade);
		}
	}
}
