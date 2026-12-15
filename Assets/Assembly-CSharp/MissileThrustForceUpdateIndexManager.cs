public static class MissileThrustForceUpdateIndexManager
{
	private static int m_index = 0;

	public static int index
	{
		get
		{
			if (m_index >= 2)
			{
				m_index = 0;
			}
			else
			{
				m_index++;
			}
			return m_index;
		}
	}
}
