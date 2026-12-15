using UnityEngine;

namespace NeoAi;

public abstract class Agent : MonoBehaviour
{
	protected Transform m_SelfTransform;

	protected virtual void Awake()
	{
		m_SelfTransform = base.transform;
	}
}
