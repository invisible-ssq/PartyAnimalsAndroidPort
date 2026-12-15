using System.Collections;
using Character;
using Replay;
using UnityEngine;

public class ReplayDestroyable : MonoBehaviour
{
	private ReplayManager manager;

	public int destroyTime = 0;

	private bool destroyed = false;

	private bool isStarted;

	private bool isLastFixedUpdateInReplaying;

	private SceneObjectNetworkHelper m_SceneObjectNetworkHelper;

	private void Start()
	{
		isStarted = true;
		manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_SceneObjectNetworkHelper = GetComponent<SceneObjectNetworkHelper>();
		if (manager == null || !manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
		}
	}

	private void FixedUpdate()
	{
		if (!isStarted || !destroyed)
		{
			return;
		}
		if (m_SceneObjectNetworkHelper != null && manager.isReplaying)
		{
			if (isLastFixedUpdateInReplaying != manager.isReplaying)
			{
				m_SceneObjectNetworkHelper.isShown = true;
			}
			if (manager.replayCurIdx == destroyTime)
			{
				m_SceneObjectNetworkHelper.isShown = false;
			}
		}
		isLastFixedUpdateInReplaying = manager.isReplaying;
	}

	public void FakeDestroy()
	{
		if (m_SceneObjectNetworkHelper != null)
		{
			m_SceneObjectNetworkHelper.isShown = false;
		}
		GetComponent<Collider>().enabled = false;
		base.transform.position = new Vector3(10000f, 10000f, 10000f);
		if (GetComponent<Weapon>() != null && GetComponent<Weapon>().Owner != null)
		{
			GetComponent<Weapon>().Owner.GetComponent<MainController>().CharacterDropWeapon();
		}
		destroyTime = manager.recordIdx;
		destroyed = true;
		StartCoroutine(HideCountDown());
	}

	private IEnumerator HideCountDown()
	{
		yield return new WaitForSeconds(10f);
		while (manager.isReplaying)
		{
			yield return new WaitForSeconds(10f);
		}
		Object.Destroy(base.gameObject);
	}
}
