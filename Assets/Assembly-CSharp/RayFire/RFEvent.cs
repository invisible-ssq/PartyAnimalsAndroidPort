namespace RayFire;

public class RFEvent
{
	public delegate void EventAction(RayfireRigid rigid);

	public event EventAction LocalEvent;

	public void InvokeLocalEvent(RayfireRigid rigid)
	{
		if (this.LocalEvent != null)
		{
			this.LocalEvent(rigid);
		}
	}
}
