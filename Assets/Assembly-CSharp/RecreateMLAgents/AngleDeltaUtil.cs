using UnityEngine;

namespace RecreateMLAgents;

public class AngleDeltaUtil
{
	public float initDeg;

	public float prevDeg;

	public float currDeg;

	public float delta;

	private bool initialized;

	private Quaternion selfRot;

	private Vector3 selfPos;

	private Vector3 desPos;

	public void Reset()
	{
		initDeg = float.MaxValue;
		prevDeg = float.MaxValue;
		currDeg = float.MaxValue;
		delta = float.MaxValue;
		initialized = false;
	}

	public void Tick(Quaternion sRot, Vector3 sPos, Vector3 dPos)
	{
		if (!initialized)
		{
			Init(sRot, sPos, dPos);
		}
		selfRot = sRot;
		selfPos = sPos;
		desPos = dPos;
		currDeg = CalcDeg();
		delta = prevDeg - currDeg;
		prevDeg = currDeg;
	}

	private void Init(Quaternion sRot, Vector3 sPos, Vector3 dPos)
	{
		selfRot = sRot;
		selfPos = sPos;
		desPos = dPos;
		initDeg = CalcDeg();
		prevDeg = initDeg;
		currDeg = initDeg;
		delta = 0f;
		initialized = true;
	}

	private float CalcDeg()
	{
		Vector3 vector = selfRot * Vector3.up * -1f;
		Vector2 from = new Vector2(vector.x, vector.z);
		Vector3 vector2 = desPos - selfPos;
		Vector2 to = new Vector2(vector2.x, vector2.z);
		return Vector2.Angle(from, to);
	}
}
