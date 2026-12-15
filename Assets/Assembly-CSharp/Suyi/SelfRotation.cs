using UnityEngine;

namespace Suyi;

[RequireComponent(typeof(Rigidbody))]
public class SelfRotation : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public Vector3 RotationSpeed = new Vector3(0f, 200f, 0f);

	private Rigidbody m_Rb;

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		Quaternion quaternion = Quaternion.AngleAxis(RotationSpeed.y * GreenUtility.DeltaTime, Vector3.up) * Quaternion.AngleAxis(RotationSpeed.x * GreenUtility.DeltaTime, Vector3.right) * Quaternion.AngleAxis(RotationSpeed.z * GreenUtility.DeltaTime, Vector3.forward);
		m_Rb.MoveRotation(m_Rb.rotation * quaternion);
	}

	private void Awake()
	{
		m_Rb = GetComponent<Rigidbody>();
	}

	private void OnEnable()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDisable()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}
}
