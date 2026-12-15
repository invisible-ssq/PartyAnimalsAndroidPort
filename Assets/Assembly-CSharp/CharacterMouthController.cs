using Character;
using UnityEngine;

public class CharacterMouthController : MonoBehaviour, MainController.IIsConsciousChangedCallback
{
	private MainController m_mainController;

	public float normalSpring;

	public float normalDrag;

	[Space(10f)]
	public float unconsciousSpring;

	public float unconsciousDrag;

	[Space(10f)]
	public CustomJoint mouth;

	public MainController MainController
	{
		set
		{
			if (value != null && value != m_mainController)
			{
				value.AddIsConsciousChangedCallback(this);
				m_mainController = value;
				mouth.spring = normalSpring;
				mouth.drag = normalDrag;
			}
		}
	}

	private void OnDestroy()
	{
		if (m_mainController != null)
		{
			m_mainController.RemoveIsConsciousChangedCallback(this);
		}
	}

	public void OnIsConsciousChanged(MainController mainController, MainController hitter, bool isConscious)
	{
		if (m_mainController != null)
		{
			if (!isConscious)
			{
				mouth.spring = unconsciousSpring;
				mouth.drag = unconsciousDrag;
			}
			else
			{
				mouth.spring = normalSpring;
				mouth.drag = normalDrag;
			}
		}
	}
}
