namespace RayFire;

public class RFDemolitionEvent : RFEvent
{
	public static event EventAction GlobalEvent;

	public static void InvokeGlobalEvent(RayfireRigid rigid)
	{
		if (RFDemolitionEvent.GlobalEvent != null)
		{
			RFDemolitionEvent.GlobalEvent(rigid);
		}
	}
}
