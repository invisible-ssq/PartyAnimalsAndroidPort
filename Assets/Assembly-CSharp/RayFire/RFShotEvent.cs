namespace RayFire;

public class RFShotEvent
{
	public delegate void EventAction(RayfireGun gun);

	public static event EventAction GlobalEvent;

	public event EventAction LocalEvent;

	public static void InvokeGlobalEvent(RayfireGun gun)
	{
		if (RFShotEvent.GlobalEvent != null)
		{
			RFShotEvent.GlobalEvent(gun);
		}
	}

	public void InvokeLocalEvent(RayfireGun gun)
	{
		if (this.LocalEvent != null)
		{
			this.LocalEvent(gun);
		}
	}
}
