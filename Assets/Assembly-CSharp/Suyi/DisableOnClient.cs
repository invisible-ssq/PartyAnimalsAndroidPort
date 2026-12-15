using UnityEngine;

namespace Suyi;

public class DisableOnClient : MonoBehaviour
{
	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
