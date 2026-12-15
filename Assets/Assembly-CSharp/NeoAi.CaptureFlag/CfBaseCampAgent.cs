using Pathfinding;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class CfBaseCampAgent : CfZoneAdministorAgent, ICfBaseCampContext
{
	protected Zone m_Zone = Zone.None;

	[SerializeField]
	protected ThrowObjHint m_ThrowHint;

	public override Zone Zone => m_Zone;

	public void SetZone(Zone zone)
	{
		m_Zone = zone;
	}

	public void SetThrowObjHint(ThrowObjHint hint)
	{
		m_ThrowHint = hint;
	}

	ICfZoneAdministorContext ICfBaseCampContext.GetZoneAdministorContext()
	{
		return this;
	}

	IThrowObjContext ICfBaseCampContext.GetZoneThrowHint(Vector3 pos)
	{
		return m_ThrowHint;
	}
}
