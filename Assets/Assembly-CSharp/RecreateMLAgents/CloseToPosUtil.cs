using UnityEngine;

namespace RecreateMLAgents;

public class CloseToPosUtil
{
	public Vector3 currentNormalizedDir { get; private set; }

	public float totalDistance { get; set; } = float.MaxValue;


	public float currentDistance { get; private set; } = float.MaxValue;


	public float lastDistance { get; set; } = float.MaxValue;


	public bool inited { get; private set; }

	public Vector3 selfPos { get; set; }

	public Vector3 desPos { get; set; }

	public void Init(float distance)
	{
		distance = Mathf.Max(1f, distance);
		totalDistance = distance;
		currentDistance = distance;
		lastDistance = distance;
		inited = true;
	}

	public void Deinit()
	{
		totalDistance = float.MaxValue;
		currentDistance = float.MaxValue;
		lastDistance = float.MaxValue;
		inited = false;
	}

	public float Tick()
	{
		Vector3 value = desPos - selfPos;
		currentNormalizedDir = Vector3.Normalize(value);
		currentDistance = value.magnitude;
		float result = lastDistance - currentDistance;
		lastDistance = currentDistance;
		return result;
	}
}
