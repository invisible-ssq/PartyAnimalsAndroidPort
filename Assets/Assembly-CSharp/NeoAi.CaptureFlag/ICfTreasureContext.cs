using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfTreasureContext
{
	Vector3 GetPosition();

	Vector3 GetForward();

	Vector3 GetClosestPointOnBound(Vector3 pos);

	ShoppingBag GetRootBag();

	int GetId();

	bool IsGrabbedBy(ICfPlayerContext player);

	bool IsGrabbedBy(ref List<ICfPlayerContext> owners);

	bool IsGrabbed();

	bool IsGrabbedByTeammates(ICfPlayerContext player);

	bool IsGrabbedByEnemies(ICfPlayerContext player);

	float Radius();

	float Assessment();

	void Sync();
}
