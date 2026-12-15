using UnityEngine;

public class SandbagCollisionTest : MonoBehaviour
{
	private void OnCollisionEnter(Collision other)
	{
		Debug.LogFormat("[SandbagCollisionTest] OnCollisionEnter other:{0}", other.gameObject.name);
	}
}
