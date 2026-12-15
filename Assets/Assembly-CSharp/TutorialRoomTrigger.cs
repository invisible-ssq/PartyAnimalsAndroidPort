using UnityEngine;

public class TutorialRoomTrigger : MonoBehaviour
{
	public int level;

	public TutorialType task;

	private bool m_TaskSet;

	private int m_ColliderCount;

	private float m_Timer;

	private void Update()
	{
		if (m_TaskSet || SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentTask == task)
		{
			return;
		}
		if (m_ColliderCount > 0)
		{
			m_Timer += Time.deltaTime;
			if (m_Timer > 1f)
			{
				SingletonMonoBehaviour<TutorialLevelManager>.singleton.SetLevel(level);
				if (task != 0)
				{
					SingletonMonoBehaviour<TutorialLevelManager>.singleton.SetTask(task);
				}
				m_TaskSet = true;
			}
		}
		else
		{
			m_Timer = 0f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character") && !other.transform.parent.name.Contains("Ai"))
		{
			m_ColliderCount++;
			SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentInRoom = level;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character") && !other.transform.parent.name.Contains("Ai"))
		{
			m_ColliderCount--;
		}
	}
}
