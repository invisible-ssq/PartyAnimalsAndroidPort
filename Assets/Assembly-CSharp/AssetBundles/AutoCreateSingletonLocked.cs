namespace AssetBundles;

public class AutoCreateSingletonLocked<T> where T : class, new()
{
	private static T s_Singleton;

	private static object m_Lock = new object();

	public static T singleton
	{
		get
		{
			lock (m_Lock)
			{
				if (s_Singleton == null)
				{
					s_Singleton = new T();
				}
			}
			return s_Singleton;
		}
	}
}
