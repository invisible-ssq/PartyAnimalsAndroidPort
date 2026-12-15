using UnityEngine;

namespace RecreateMLAgents;

public class DistanceDeltaUtil : MonoBehaviour
{
	public float initDist;

	public float currDist;

	public float prevDist;

	public float delta;

	public Vector2 dirVec = Vector2.zero;

	private bool initialized;

	private Vector3 selfPos;

	private Vector3 desPos;

	private Vector3 tmpV3;

	public void Reset()
	{
		initDist = float.MaxValue;
		currDist = float.MaxValue;
		prevDist = float.MaxValue;
		delta = float.MaxValue;
		dirVec = Vector2.zero;
		initialized = false;
	}

	public void Tick(Vector3 sPos, Vector3 dPos)
	{
		if (!initialized)
		{
			Init(sPos, dPos);
		}
		selfPos = sPos;
		desPos = dPos;
		tmpV3 = desPos - selfPos;
		dirVec.x = tmpV3.x;
		dirVec.y = tmpV3.z;
		currDist = dirVec.magnitude;
		delta = prevDist - currDist;
		prevDist = currDist;
	}

	private void Init(Vector3 sPos, Vector3 dPos)
	{
		selfPos = sPos;
		desPos = dPos;
		tmpV3 = desPos - selfPos;
		dirVec.x = tmpV3.x;
		dirVec.y = tmpV3.z;
		initDist = dirVec.magnitude;
		currDist = initDist;
		prevDist = initDist;
		delta = 0f;
		initialized = true;
	}
}
