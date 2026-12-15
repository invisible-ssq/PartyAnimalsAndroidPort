using UnityEngine;

public class TutorialDoorSafetyCheck : MonoBehaviour
{
	private int m_ColliderCount;

	private TutorialDoor m_TutorialDoor;

	private void Start()
	{
		m_TutorialDoor = base.transform.parent.GetComponent<TutorialDoor>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character") || other.gameObject.layer == LayerMask.NameToLayer("Props") || other.gameObject.layer == LayerMask.NameToLayer("Weapon"))
		{
			m_ColliderCount++;
			if (!m_TutorialDoor.isClosed)
			{
				m_TutorialDoor.isCharacterStuck = true;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character") || other.gameObject.layer == LayerMask.NameToLayer("Props") || other.gameObject.layer == LayerMask.NameToLayer("Weapon"))
		{
			m_ColliderCount--;
			if (!m_TutorialDoor.isClosed && m_ColliderCount == 0)
			{
				m_TutorialDoor.isCharacterStuck = false;
			}
		}
	}
}
