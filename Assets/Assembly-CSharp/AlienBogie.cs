using System.Collections;
using UnityEngine;

public class AlienBogie : SingletonMonoBehaviour<AlienBogie>
{
	public AnimationCurve AB;

	[SyncField]
	public float Duration;

	private KillAliens[] m_KillAliens;

	private void Start()
	{
		m_KillAliens = GetComponentsInChildren<KillAliens>();
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (Duration >= 1f)
			{
				Duration = 0f;
			}
			Duration += Time.deltaTime / 4f;
		}
		base.transform.position = new Vector3(AB.Evaluate(Duration), 0f, 0f);
	}

	public void OnAlienKilled()
	{
		bool flag = true;
		KillAliens[] killAliens = m_KillAliens;
		foreach (KillAliens killAliens2 in killAliens)
		{
			if (killAliens2.gameObject.activeInHierarchy)
			{
				flag = false;
			}
		}
		if (flag)
		{
			StartCoroutine(RespawnAliens());
		}
	}

	private IEnumerator RespawnAliens()
	{
		yield return new WaitForSeconds(1f);
		KillAliens[] killAliens = m_KillAliens;
		foreach (KillAliens alien in killAliens)
		{
			alien.gameObject.SetActive(value: true);
		}
	}
}
