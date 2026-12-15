namespace RayFire;

public class RFActivationEvent : RFEvent
{
	public static event EventAction GlobalEvent;

	public static void InvokeGlobalEvent(RayfireRigid rigid)
	{
		if (RFActivationEvent.GlobalEvent != null)
		{
			RFActivationEvent.GlobalEvent(rigid);
		}
	}
}
