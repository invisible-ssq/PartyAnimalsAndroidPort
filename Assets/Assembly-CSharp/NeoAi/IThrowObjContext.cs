using UnityEngine;

namespace NeoAi;

public interface IThrowObjContext
{
	Vector3 GetThrowPosition();

	Vector3 GetThrowDirection();

	void GetThrowBoundResult(Vector3 pos, ref bool inside, ref float dis);

	float GetThrowGap();
}
