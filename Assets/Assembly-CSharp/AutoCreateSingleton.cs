public class AutoCreateSingleton<T> where T : class, new()
{
	private static T s_Singleton;

	public static T singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				s_Singleton = new T();
			}
			return s_Singleton;
		}
	}
}
