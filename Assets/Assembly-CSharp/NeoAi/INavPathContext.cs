using UnityEngine;

namespace NeoAi;

public interface INavPathContext
{
	Vector3 GetDestination();

	Vector3 GetNextFramePos();

	Vector3 GetMoveStickX();

	Vector3 GetMoveStickY();
}
