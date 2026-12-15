using UnityEngine;

public class SingletonMonoBehaviour<T> : NetworkBehaviour where T : MonoBehaviour
{
	protected static T m_Singleton;

	public static T singleton => m_Singleton;

	protected virtual void Awake()
	{
		if (m_Singleton != null)
		{
			Debug.LogErrorFormat(m_Singleton.gameObject, "{0} already exist, game object name:{1}, another game object name:{2}", typeof(T), base.gameObject.name, m_Singleton.gameObject.name);
			Object.Destroy(this);
		}
		else
		{
			m_Singleton = this as T;
		}
	}

	protected virtual void OnDestroy()
	{
		if (m_Singleton == this as T)
		{
			m_Singleton = null;
		}
	}
}
