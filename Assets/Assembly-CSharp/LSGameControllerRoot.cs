using System.Collections.Generic;
using Character;
using UnityEngine;

public class LSGameControllerRoot : BaseGameController
{
	private GameObject m_DebuffBox;

	public new static LSGameControllerRoot singleton => SingletonMonoBehaviour<BaseGameController>.m_Singleton as LSGameControllerRoot;

	public override float powerConsumptionRatio => 0.5f;

	protected override void OnDestroy()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Clear();
		}
		base.OnDestroy();
	}

	protected List<MainController> GetAlivePlayerList()
	{
		List<MainController> list = new List<MainController>();
		for (int i = 0; i < SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count; i++)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList[i];
			if (mainController.isPlaying && !mainController.GetIsCharacterDead())
			{
				list.Add(mainController);
			}
		}
		return list;
	}

	public void DestroryDebuffBox(bool isFakeDestroy)
	{
		if (m_DebuffBox != null)
		{
			if (isFakeDestroy)
			{
				ReplayDestroyable component = m_DebuffBox.GetComponent<ReplayDestroyable>();
				component.FakeDestroy();
				CustomizedDebuff component2 = m_DebuffBox.GetComponent<CustomizedDebuff>();
				component2.DisableDamage();
			}
			else
			{
				Object.Destroy(m_DebuffBox);
				m_DebuffBox = null;
			}
		}
	}

	protected void AddBuffToPlayer()
	{
	}
}
