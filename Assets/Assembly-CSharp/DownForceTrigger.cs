using UnityEngine;

public class DownForceTrigger : MonoBehaviour
{
	public float _downForce = -10f;

	public float _honrizonForce = 10f;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Green") && !SingletonMonoBehaviour<Wave>.singleton.m_WaveComing)
		{
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			attachedRigidbody.AddForce(0f, _downForce, _honrizonForce);
		}
		else if (other != null && other.name.StartsWith("Green"))
		{
			Rigidbody attachedRigidbody2 = other.attachedRigidbody;
			attachedRigidbody2.AddForce(0f, _downForce * (SingletonMonoBehaviour<Wave>.singleton.m_Timer / 20f), _honrizonForce * (SingletonMonoBehaviour<Wave>.singleton.m_Timer / 10f));
		}
	}
}
