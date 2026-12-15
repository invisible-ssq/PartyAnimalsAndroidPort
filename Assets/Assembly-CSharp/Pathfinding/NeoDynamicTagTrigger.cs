using UnityEngine;

namespace Pathfinding;

public class NeoDynamicTagTrigger : MonoBehaviour
{
	[SerializeField]
	protected TriggerTag m_Trigger = TriggerTag.None;

	public TriggerTag Trigger
	{
		get
		{
			return m_Trigger;
		}
		set
		{
			m_Trigger = value;
		}
	}

	public bool isAdapter(TriggerTag tag)
	{
		return m_Trigger == tag;
	}
}
