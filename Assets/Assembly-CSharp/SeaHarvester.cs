using System.Collections.Generic;
using Character;
using UnityEngine;

public class SeaHarvester : MonoBehaviour
{
	private CharacterCollecterInTrigger m_CharacterCollecterInTrigger;

	private void Awake()
	{
		if (BoltNetwork.isRunning && BoltNetwork.isClient)
		{
			Object.Destroy(this);
		}
		else
		{
			m_CharacterCollecterInTrigger = base.gameObject.AddComponent<CharacterCollecterInTrigger>();
		}
	}

	private void Update()
	{
		foreach (KeyValuePair<MainController, List<Rigidbody>> item in m_CharacterCollecterInTrigger.mainConToRbDic)
		{
			MainController key = item.Key;
			if (key != null && !key.GetIsCharacterDead() && (key.powerForDisplay == 0 || !key.isConscious))
			{
				Debug.LogFormat("[SeaHarvester] InstantKillByHarvester:{0}", key);
				key.InstantKillByHarvester();
			}
		}
	}
}
