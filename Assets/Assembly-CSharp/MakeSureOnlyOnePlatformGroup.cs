using UnityEngine;

public class MakeSureOnlyOnePlatformGroup : MonoBehaviour
{
	private void Awake()
	{
		MakeSureOnlyOneBridge[] array = Object.FindObjectsOfType<MakeSureOnlyOneBridge>();
		foreach (MakeSureOnlyOneBridge makeSureOnlyOneBridge in array)
		{
			if (makeSureOnlyOneBridge != this)
			{
				Object.Destroy(makeSureOnlyOneBridge.gameObject);
			}
		}
	}
}
