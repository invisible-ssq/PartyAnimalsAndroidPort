using DG.Tweening;
using UnityEngine;

public class FalseRespawn : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("CannonBallO"))
		{
			Sequence s = DOTween.Sequence();
			s.AppendInterval(3f);
			s.AppendCallback(delegate
			{
				other.GetComponent<Transform>().position = new Vector3(-10.9f, 11f, -19f);
			});
		}
		if (other.name.StartsWith("CannonBallB"))
		{
			Sequence s2 = DOTween.Sequence();
			s2.AppendInterval(3f);
			s2.AppendCallback(delegate
			{
				other.GetComponent<Transform>().position = new Vector3(5.2f, 11f, 7.5f);
			});
		}
	}
}
