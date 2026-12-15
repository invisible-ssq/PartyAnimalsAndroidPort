using Pathfinding;
using UnityEngine;

namespace NeoAi.CaptureFlag;

[ExecuteInEditMode]
public class CfCampContextWrapper : CfZoneContextWrapper<CfBaseCampAgent>
{
	[SerializeField]
	protected Zone m_Zone = Zone.None;

	[SerializeField]
	protected ThrowObjHint m_ThrowHint;

	protected override void Awake()
	{
		base.Awake();
		m_Context.SetZone(m_Zone);
		m_Context.SetThrowObjHint(m_ThrowHint);
	}

	protected void OnDrawGizmos()
	{
	}
}
