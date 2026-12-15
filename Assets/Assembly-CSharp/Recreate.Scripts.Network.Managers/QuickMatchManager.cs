using UnityEngine;

namespace Recreate.Scripts.Network.Managers;

public class QuickMatchManager : MonoBehaviour
{
	protected static QuickMatchManager m_Singleton;

	public static QuickMatchManager singleton => m_Singleton;

	private void Awake()
	{
		m_Singleton = this;
	}
}
