using Rewired;

public class ControllerButton
{
	private string m_Name;

	private int m_ActionId;

	private bool m_IsInitialized;

	public ControllerButton(string name)
	{
		m_Name = name;
		m_ActionId = -1;
		m_IsInitialized = false;
	}

	public int GetActionId()
	{
		if (!m_IsInitialized)
		{
			if (!ReInput.isReady)
			{
				return -1;
			}
			m_ActionId = ReInput.mapping.GetActionId(m_Name);
		}
		return m_ActionId;
	}
}
