using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingLeaveManager : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public Transform selfTransform;

	private readonly HashSet<FallingLeaf> fallingLeaves = new HashSet<FallingLeaf>();

	public GameObject leafGo;

	public Vector3 windDirection = Vector3.forward;

	public float windStrength = 1f;

	public BoxCollider windZone_Red;

	public BoxCollider notResetZone_Green;

	public Transform spawnPoint;

	public float spawnPointMaxRandomRange = 2f;

	public int leafCount = 1;

	private float m_waitForFixedUpdate = 0f;

	private void Start()
	{
		windZone_Red.enabled = false;
		notResetZone_Green.enabled = false;
		GreenBehaviour.AddIGreenBehaviour(this);
		GreenBehaviour.StartGreenCoroutine(SpawnLeave(), this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		Matrix4x4 localToWorldMatrix = selfTransform.localToWorldMatrix;
		Vector3 vector = localToWorldMatrix.MultiplyPoint3x4(windZone_Red.center);
		Vector3 vector2 = windZone_Red.size * 0.5f;
		Vector3 windZoneMax = vector + vector2;
		Vector3 windZoneMin = vector - vector2;
		Vector3 vector3 = localToWorldMatrix.MultiplyPoint3x4(notResetZone_Green.center);
		Vector3 vector4 = notResetZone_Green.size * 0.5f;
		Vector3 notResetZoneMax = vector3 + vector4;
		Vector3 notResetZoneMin = vector3 - vector4;
		Vector3 normalized = windDirection.normalized;
		foreach (FallingLeaf fallingLeaf in fallingLeaves)
		{
			if (fallingLeaf != null)
			{
				fallingLeaf.CustomFixedUpdate(normalized, windStrength, windZoneMax, windZoneMin, notResetZoneMax, notResetZoneMin);
			}
		}
	}

	private IEnumerator SpawnLeave()
	{
		float t = Random.Range(0.05f, 0.5f);
		while (t > 0f)
		{
			t -= Time.fixedDeltaTime;
			yield return m_waitForFixedUpdate;
		}
		GameObject newLeaf = Object.Instantiate(leafGo, spawnPoint.position + Random.insideUnitSphere * spawnPointMaxRandomRange, Quaternion.Euler(Random.insideUnitSphere * 180f));
		newLeaf.transform.parent = selfTransform;
		fallingLeaves.Add(newLeaf.GetComponent<FallingLeaf>());
		leafCount--;
		if (leafCount > 0)
		{
			GreenBehaviour.StartGreenCoroutine(SpawnLeave(), this);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
		Gizmos.DrawCube(selfTransform.localToWorldMatrix.MultiplyPoint3x4(windZone_Red.center), windZone_Red.size);
		Gizmos.color = new Color(0.08f, 1f, 0f, 0.5f);
		Gizmos.DrawCube(selfTransform.localToWorldMatrix.MultiplyPoint3x4(notResetZone_Green.center), notResetZone_Green.size);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}
}
