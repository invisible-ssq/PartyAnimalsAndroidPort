using UnityEngine;

public class MoveCtfBall : MonoBehaviour
{
	private GameObject CtfBallCenter;

	private void Awake()
	{
		CtfBallCenter = base.transform.Find("CTFBallCentral").gameObject;
	}

	public void MoveToPosition(Vector3 targetPos)
	{
		Vector3 vector = targetPos - CtfBallCenter.transform.position;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			base.transform.GetChild(i).position += vector;
		}
	}
}
