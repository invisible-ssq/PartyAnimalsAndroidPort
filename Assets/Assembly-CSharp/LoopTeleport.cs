using Character;
using UnityEngine;

public class LoopTeleport : MonoBehaviour
{
	public GameObject teleportPos;

	private Vector3 m_pos = Vector3.zero;

	private void Start()
	{
		m_pos = teleportPos.transform.position;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("GreenChest"))
		{
			Vector3 newPos = new Vector3(m_pos.x, other.transform.parent.GetComponent<MainController>().skinHipPos.y, m_pos.z);
			other.transform.parent.GetComponent<MainController>().ResetPosition(newPos);
		}
	}
}
