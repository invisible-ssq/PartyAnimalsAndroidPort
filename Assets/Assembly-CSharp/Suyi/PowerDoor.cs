using DG.Tweening;
using UnityEngine;

namespace Suyi;

public class PowerDoor : NetworkBehaviour
{
	public Transform TargetDoor;

	public Transform TargetUI;

	public PowerSocket DoorSocket;

	public float FullUpDuration;

	public float FullDownDuration;

	public float[] DoorProgressCheckPoints;

	[SyncField]
	public float m_Progress;

	private float m_LowestProgressClamp = 0f;

	private bool m_IsFullyCharged;

	private void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Vector3 localScale = TargetUI.localScale;
			localScale.y = m_Progress;
			TargetUI.localScale = localScale;
		}
		else
		{
			if (m_IsFullyCharged)
			{
				return;
			}
			Vector3 localScale2 = TargetUI.localScale;
			localScale2.y = m_Progress;
			TargetUI.localScale = localScale2;
			if (DoorSocket.IsPluggedIn)
			{
				m_Progress += Time.deltaTime * (1f / FullUpDuration);
				if (m_Progress >= 1f)
				{
					TargetDoor.DOLocalMoveY(10f, 1f).SetRelative(isRelative: true);
					m_IsFullyCharged = true;
				}
				for (int i = 0; i < DoorProgressCheckPoints.Length; i++)
				{
					if (m_Progress >= DoorProgressCheckPoints[i] && m_LowestProgressClamp <= DoorProgressCheckPoints[i])
					{
						m_LowestProgressClamp = DoorProgressCheckPoints[i];
					}
				}
			}
			else if (!(m_Progress <= m_LowestProgressClamp))
			{
				m_Progress -= Time.deltaTime * (1f / FullDownDuration);
			}
		}
	}
}
