using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfZoneAdministorContext
{
	int GetPossessedAssessment();

	int GetConvenientToOwnTreasureCount();

	bool IsTreasureHolding(ICfTreasureContext treasure);

	bool IsTreasureNearBy(ICfTreasureContext treasure);

	bool IsEnemy(IPlayerContext player);

	List<ICfTreasureContext> GetTreasuresNearBy();

	List<ICfTreasureContext> GetTreasuresHolding();

	List<IPlayerContext> GetEnemiesNearBy();

	List<IPlayerContext> GetTeammatesNearBy();

	float InfulenceRange();

	Vector3 GetPosition();

	Zone GetZone();
}
