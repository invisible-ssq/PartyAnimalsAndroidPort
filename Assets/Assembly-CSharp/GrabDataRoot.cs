using System.Collections.Generic;
using System.Linq;
using Character;
using UnityEngine;

public class GrabDataRoot : PropGrabMonitor
{
	private Dictionary<MainController, int> m_Team1GrabbingDictionary = new Dictionary<MainController, int>();

	private Dictionary<MainController, int> m_Team2GrabbingDictionary = new Dictionary<MainController, int>();

	private Dictionary<MainController, int> m_Team1UngrabbedDictionary = new Dictionary<MainController, int>();

	private Dictionary<MainController, int> m_Team2UngrabbedDictionary = new Dictionary<MainController, int>();

	public MainController GetLastGrabbedCharacter(int teamIndex)
	{
		Dictionary<MainController, int> dictionary = null;
		Dictionary<MainController, int> dictionary2 = null;
		switch (teamIndex)
		{
		case 1:
			dictionary = m_Team1GrabbingDictionary;
			dictionary2 = m_Team1UngrabbedDictionary;
			break;
		case 2:
			dictionary = m_Team2GrabbingDictionary;
			dictionary2 = m_Team2UngrabbedDictionary;
			break;
		default:
			return null;
		}
		MainController mainController = null;
		int frame = int.MaxValue;
		foreach (KeyValuePair<MainController, int> item in dictionary.Where((KeyValuePair<MainController, int> keyValuePair) => keyValuePair.Key != null && keyValuePair.Value < frame))
		{
			frame = item.Value;
			mainController = item.Key;
		}
		if (mainController != null)
		{
			return mainController;
		}
		frame = int.MinValue;
		foreach (KeyValuePair<MainController, int> item2 in dictionary2.Where((KeyValuePair<MainController, int> keyValuePair) => keyValuePair.Key != null && keyValuePair.Value > frame))
		{
			mainController = item2.Key;
			frame = item2.Value;
		}
		return mainController;
	}

	public override void GrabByImplement(GameObject character, bool isLeft)
	{
		MainController component = character.GetComponent<MainController>();
		Dictionary<MainController, int> dictionary = null;
		Dictionary<MainController, int> dictionary2 = null;
		if (component.teamIndex == 1)
		{
			dictionary = m_Team1GrabbingDictionary;
			dictionary2 = m_Team1UngrabbedDictionary;
		}
		else if (component.teamIndex == 2)
		{
			dictionary = m_Team2GrabbingDictionary;
			dictionary2 = m_Team2UngrabbedDictionary;
		}
		if (dictionary != null)
		{
			if (dictionary.ContainsKey(component))
			{
				dictionary[component] = Time.frameCount;
			}
			else
			{
				dictionary.Add(component, Time.frameCount);
			}
		}
		dictionary2?.Remove(component);
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		Dictionary<MainController, int> dictionary = null;
		Dictionary<MainController, int> dictionary2 = null;
		if (mainController.teamIndex == 1)
		{
			dictionary = m_Team1GrabbingDictionary;
			dictionary2 = m_Team1UngrabbedDictionary;
		}
		else if (mainController.teamIndex == 2)
		{
			dictionary = m_Team2GrabbingDictionary;
			dictionary2 = m_Team2UngrabbedDictionary;
		}
		dictionary?.Remove(mainController);
		if (dictionary2 != null)
		{
			if (dictionary2.ContainsKey(mainController))
			{
				dictionary2[mainController] = Time.frameCount;
			}
			else
			{
				dictionary2.Add(mainController, Time.frameCount);
			}
		}
	}
}
