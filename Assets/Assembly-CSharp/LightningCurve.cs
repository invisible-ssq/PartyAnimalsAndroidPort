using UnityEngine;

public class LightningCurve : MonoBehaviour
{
	public GameObject LightningPoint;

	public GameObject TargetPoint;

	public Vector3 StartPos;

	public Vector3 TargetPos;

	private Vector3 LightningVarPos;

	public bool IsShocking;

	public ElectricStates ES;

	private void Start()
	{
	}

	private void Update()
	{
		if (!IsShocking)
		{
			StartPos = base.transform.position;
			TargetPos = TargetPoint.transform.position;
			LightningPoint.transform.position = StartPos;
		}
		if (IsShocking)
		{
			if ((double)Vector3.Magnitude(base.transform.position - TargetPos) > 0.05)
			{
				base.transform.position = base.transform.position + (TargetPos - StartPos) / 10f;
				LightningPoint.transform.position += new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
			}
			else
			{
				IsShocking = false;
			}
		}
	}
}
