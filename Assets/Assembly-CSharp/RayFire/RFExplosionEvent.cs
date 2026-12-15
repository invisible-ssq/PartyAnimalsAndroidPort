namespace RayFire;

public class RFExplosionEvent
{
	public delegate void EventAction(RayfireBomb bomb);

	public static event EventAction GlobalEvent;

	public event EventAction LocalEvent;

	public static void InvokeGlobalEvent(RayfireBomb bomb)
	{
		if (RFExplosionEvent.GlobalEvent != null)
		{
			RFExplosionEvent.GlobalEvent(bomb);
		}
	}

	public void InvokeLocalEvent(RayfireBomb bomb)
	{
		if (this.LocalEvent != null)
		{
			this.LocalEvent(bomb);
		}
	}
}
