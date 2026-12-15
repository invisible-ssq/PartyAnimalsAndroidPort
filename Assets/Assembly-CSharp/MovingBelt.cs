using System;
using UnityEngine;

public class MovingBelt : MonoBehaviour
{
	private GameObject _MovingBelt;

	private float MoveZ;

	private float MoveY;

	private Vector3 OrgPos;

	private Vector3 OrgRot;

	public float SpinSpeed = 1f;

	public float BeltLength = 4f;

	private void Start()
	{
		_MovingBelt = base.gameObject;
		MoveY = _MovingBelt.transform.localPosition.y;
		MoveZ = _MovingBelt.transform.localPosition.z;
	}

	private void FixedUpdate()
	{
		if (_MovingBelt.transform.parent != null)
		{
			OrgPos = _MovingBelt.transform.parent.position;
			OrgRot = _MovingBelt.transform.parent.rotation.eulerAngles;
			if (MoveZ < BeltLength && MoveY >= 1f)
			{
				MoveZ += 0.02f * SpinSpeed;
				MoveY = 1f;
				_MovingBelt.GetComponentInChildren<Rigidbody>().MovePosition(OrgPos + _MovingBelt.transform.parent.transform.forward * MoveZ + _MovingBelt.transform.parent.transform.up * MoveY);
			}
			else if (MoveZ >= BeltLength && MoveY > -1f)
			{
				MoveY -= 0.01f * SpinSpeed;
				MoveZ = BeltLength;
				_MovingBelt.GetComponentInChildren<Rigidbody>().MovePosition(OrgPos + _MovingBelt.transform.parent.transform.forward * (MoveZ + Mathf.Sin((MoveY - 1f) * (float)Math.PI / -2f)) + _MovingBelt.transform.parent.transform.up * Mathf.Cos((MoveY - 1f) * (float)Math.PI / -2f));
				_MovingBelt.GetComponentInChildren<Rigidbody>().MoveRotation(Quaternion.Euler(OrgRot + new Vector3((Mathf.Cos((MoveY + 1f) * (float)Math.PI / -2f) + 1f) * 90f - 0f, 0f, 0f)));
			}
			else if (MoveZ > 0f - BeltLength && MoveY <= -1f)
			{
				MoveZ -= 0.02f * SpinSpeed;
				MoveY = -1f;
				_MovingBelt.GetComponentInChildren<Rigidbody>().MovePosition(OrgPos + _MovingBelt.transform.parent.transform.forward * MoveZ + _MovingBelt.transform.parent.transform.up * MoveY);
			}
			else if (MoveZ <= 0f - BeltLength && MoveY < 1f)
			{
				MoveY += 0.01f * SpinSpeed;
				MoveZ = 0f - BeltLength;
				_MovingBelt.GetComponentInChildren<Rigidbody>().MovePosition(OrgPos + _MovingBelt.transform.parent.transform.forward * (MoveZ - Mathf.Sin((MoveY - 1f) * (float)Math.PI / -2f)) + _MovingBelt.transform.parent.transform.up * Mathf.Cos((MoveY - 1f) * (float)Math.PI / -2f));
				_MovingBelt.GetComponentInChildren<Rigidbody>().MoveRotation(Quaternion.Euler(OrgRot - new Vector3((MoveY - 1f) * -90f + 0f, 0f, 0f)));
			}
		}
	}
}
