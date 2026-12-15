using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfBaseCampContext
{
	ICfZoneAdministorContext GetZoneAdministorContext();

	IThrowObjContext GetZoneThrowHint(Vector3 pos);
}
