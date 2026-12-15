using System.Collections;
using System.Collections.Generic;

public class CoroutineManager : SingletonMonoBehaviour<CoroutineManager>
{
	private Queue<IEnumerator> s_CoroutineQueue = new Queue<IEnumerator>();

	private object s_Lock = new object();

	public void UpdateLogic()
	{
		while (s_CoroutineQueue.Count > 0)
		{
			StartCoroutine(s_CoroutineQueue.Dequeue());
		}
	}

	public void StartNewCoroutine(IEnumerator coroutine)
	{
		lock (s_Lock)
		{
			s_CoroutineQueue.Enqueue(coroutine);
		}
	}
}
