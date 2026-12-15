using System.Collections.Generic;
using NeoAi;
using UnityEngine;

[ExecuteInEditMode]
public class NewBehaviourScript123 : MonoBehaviour
{
	private GameObject[] deadZones = null;

	private void Start()
	{
		deadZones = GameObject.FindGameObjectsWithTag("DeadZone");
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		List<BoundBoxCheckResult> list = new List<BoundBoxCheckResult>();
		GameObject[] array = deadZones;
		foreach (GameObject gameObject in array)
		{
			Bounds bounds = new Bounds(gameObject.transform.position, gameObject.transform.lossyScale);
			list.Add(new BoundBoxCheckResult(gameObject.transform, base.transform.position));
		}
		bool flag = false;
		Vector3 vector = Vector3.zero;
		for (int j = 0; j < list.Count; j++)
		{
			BoundBoxCheckResult boundBoxCheckResult = list[j];
			if (boundBoxCheckResult.isInSide)
			{
				flag = true;
				vector = boundBoxCheckResult.direction;
			}
			else if (boundBoxCheckResult.distance < 1f)
			{
				flag = true;
				vector = boundBoxCheckResult.direction;
			}
		}
		Gizmos.color = (flag ? Color.red : Color.black);
		Gizmos.DrawSphere(base.transform.position, 0.3f);
		Gizmos.DrawLine(base.transform.position, base.transform.position + vector * 2f);
	}
}
