using UnityEngine;

namespace NeoAi;

public interface IWeaponContext
{
	Vector3 GetPosition();

	Vector3 GetTowards();

	int GetId();

	float GetRange();

	bool IsLongRangeWeapon();

	bool IsInRange(Vector3 pos);

	IPlayerContext GetOwner();

	bool IsGrabbedBy(IPlayerContext player);

	bool IsGrabbed();

	Transform GetSolidTransform();
}
