using UnityEngine;

public class SunkenPrimaid : MonoBehaviour
{
	public float SandRisingSpeed;

	public Vector3 OrgPos;

	private void Start()
	{
		OrgPos = base.transform.position;
	}

	private void Update()
	{
		base.transform.position += new Vector3(0f, SandRisingSpeed, 0f);
	}
}
