using Character;
using UnityEngine;

public class KnockedDownOpenMouth : MonoBehaviour, CharacterStates.IIsConsciousChangedCallback
{
	public SkinnedMeshRenderer body;

	public bool hasBlendShape = false;

	private MainController m_MainController;

	public MainController MainController
	{
		get
		{
			return m_MainController;
		}
		set
		{
			if (value != m_MainController)
			{
				value.characterStates.AddIsConsciousChangedCallback(this);
				m_MainController = value;
			}
		}
	}

	public void OnIsConsciousChanged(CharacterStates cs)
	{
		if (cs.isConscious)
		{
			CloseMouth();
		}
		else
		{
			OpenMouth();
		}
	}

	private void OpenMouth()
	{
	}

	private void CloseMouth()
	{
	}

	private void OnDestroy()
	{
		if (m_MainController != null)
		{
			m_MainController.characterStates.RemoveIsConsciousChangedCallback(this);
		}
	}
}
