using System;
using UnityEngine;

public class ScoreBoard3DCollider : MonoBehaviour
{
	public Transform teleportPositionRoot;

	public Transform[] winnerTransform4 = new Transform[4];

	public Transform[] winnerTransform3 = new Transform[3];

	public Transform[] winnerTransform2 = new Transform[2];

	public Transform[] winnerTransform1 = new Transform[1];

	public Transform winnerCenterTransform;

	public Transform loserTransform;

	private float m_LoserDistanceToCenter = 0f;

	private void Awake()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.scoreBoard3DCollider = this;
		m_LoserDistanceToCenter = loserTransform.position.z - winnerCenterTransform.position.z;
	}

	public Vector3 GetLoserPositionOdd(int index)
	{
		Vector3 position = winnerCenterTransform.position;
		float num = (float)Mathf.FloorToInt((index + 1) / 2) * 30f;
		float f = (float)Math.PI / 180f * num;
		float num2 = Mathf.Sin(f) * m_LoserDistanceToCenter;
		float num3 = Mathf.Cos(f) * m_LoserDistanceToCenter;
		if (index % 2 == 0)
		{
			position.x += num2;
		}
		else
		{
			position.x -= num2;
		}
		position.z += num3;
		return position;
	}

	public Vector3 GetLoserPositionEven(int index)
	{
		Vector3 position = winnerCenterTransform.position;
		float num = (float)Mathf.FloorToInt(index / 2) * 30f + 15f;
		float f = (float)Math.PI / 180f * num;
		float num2 = Mathf.Sin(f) * m_LoserDistanceToCenter;
		float num3 = Mathf.Cos(f) * m_LoserDistanceToCenter;
		if (index % 2 == 0)
		{
			position.x -= num2;
		}
		else
		{
			position.x += num2;
		}
		position.z += num3;
		return position;
	}
}
