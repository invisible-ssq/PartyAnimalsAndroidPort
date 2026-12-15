using UnityEngine;

namespace NeoAi;

public interface IShockWaveScene
{
	bool IsWindBursting();

	bool IsInBarrier(IPlayerContext player);

	float GetBarrierDistance(IPlayerContext player);

	Vector3 GetBarrierVelocity(IPlayerContext player);
}
