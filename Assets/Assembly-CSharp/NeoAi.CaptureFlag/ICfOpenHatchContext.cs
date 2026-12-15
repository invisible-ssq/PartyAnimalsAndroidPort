using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfOpenHatchContext
{
	Vector3 GetPosition();

	Vector3 GetPullDirection();

	bool GetIsInCoolDown();

	void Sync();
}
