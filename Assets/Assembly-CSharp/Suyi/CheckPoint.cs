using Character;
using UnityEngine;

namespace Suyi;

[RequireComponent(typeof(Collider))]
public class CheckPoint : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.ToLower().Contains("greenchest"))
		{
			SingletonMonoBehaviour<CheckPointManager>.singleton.OnRegisterCheckPoint(other.GetComponentInParent<MainController>(), base.transform);
		}
	}
}
