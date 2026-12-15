using System.Collections.Generic;
using Character;
using UnityEngine;

public class CharacterCollecterInTrigger : MonoBehaviour
{
	public interface ICharacterEnterExitChangedCallback
	{
		void OnCharacterEnter(MainController mainController);

		void OnCharacterExit(MainController mainController);
	}

	private HashSet<ICharacterEnterExitChangedCallback> m_CharacterEnterExitChangedCallbacks = new HashSet<ICharacterEnterExitChangedCallback>();

	public Dictionary<MainController, List<Rigidbody>> mainConToRbDic = new Dictionary<MainController, List<Rigidbody>>();

	public void AddCharacterEnterExitChangedCallback(ICharacterEnterExitChangedCallback callback)
	{
		m_CharacterEnterExitChangedCallbacks.Add(callback);
	}

	public void RemoveCharacterEnterExitChangedCallback(ICharacterEnterExitChangedCallback callback)
	{
		m_CharacterEnterExitChangedCallbacks.Remove(callback);
	}

	private void OnTriggerEnter(Collider other)
	{
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		if (!(attachedRigidbody != null) || !attachedRigidbody.name.Contains("Green"))
		{
			return;
		}
		MainController component = attachedRigidbody.transform.parent.GetComponent<MainController>();
		if (!(component != null))
		{
			return;
		}
		if (!mainConToRbDic.ContainsKey(component))
		{
			mainConToRbDic.Add(component, new List<Rigidbody>());
			foreach (ICharacterEnterExitChangedCallback characterEnterExitChangedCallback in m_CharacterEnterExitChangedCallbacks)
			{
				characterEnterExitChangedCallback.OnCharacterEnter(component);
			}
		}
		mainConToRbDic[component].Add(attachedRigidbody);
	}

	private void LogAllCharacterInTrigger()
	{
		foreach (KeyValuePair<MainController, List<Rigidbody>> item in mainConToRbDic)
		{
			Debug.LogFormat("[CharacterCollecterInTrigger] LogAllCharacterInTrigger:{0}", item.Key);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		if (!(attachedRigidbody != null) || !attachedRigidbody.name.Contains("Green"))
		{
			return;
		}
		MainController component = attachedRigidbody.transform.parent.GetComponent<MainController>();
		if (!(component != null) || !mainConToRbDic.ContainsKey(component))
		{
			return;
		}
		mainConToRbDic[component].Remove(attachedRigidbody);
		if (mainConToRbDic[component].Count != 0)
		{
			return;
		}
		mainConToRbDic.Remove(component);
		foreach (ICharacterEnterExitChangedCallback characterEnterExitChangedCallback in m_CharacterEnterExitChangedCallbacks)
		{
			characterEnterExitChangedCallback.OnCharacterExit(component);
		}
	}
}
