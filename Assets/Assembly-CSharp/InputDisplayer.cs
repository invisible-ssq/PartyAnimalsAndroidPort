using System.Collections.Generic;

public class InputDisplayer : AutoCreateSingleton<InputDisplayer>
{
	private Queue<KeyValuePair<long, char>> m_ClientInputs = new Queue<KeyValuePair<long, char>>(15);

	private Queue<KeyValuePair<long, char>> m_ServerInputs = new Queue<KeyValuePair<long, char>>(15);

	private long m_OnGuiCount;

	public void EnqueueLocalInput(char c)
	{
		m_ClientInputs.Enqueue(new KeyValuePair<long, char>(m_OnGuiCount, c));
	}

	public void EnqueueServerInput(char c)
	{
		m_ServerInputs.Enqueue(new KeyValuePair<long, char>(m_OnGuiCount, c));
	}
}
