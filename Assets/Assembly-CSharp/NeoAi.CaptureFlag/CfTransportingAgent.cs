namespace NeoAi.CaptureFlag;

public class CfTransportingAgent : CfZoneAdministorAgent
{
	protected Zone m_Zone = Zone.None;

	public override Zone Zone => m_Zone;
}
