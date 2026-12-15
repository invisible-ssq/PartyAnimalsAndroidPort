using Recreate.ObjectPool;
using Replay;
using UnityEngine;

namespace Recreate.Scripts.Replay;

public class WeaponProjectileReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour, ReplayManager.IIsReplayingChangedCallback
{
	private ProjectileSimulationPoolObject m_Object;

	private float[] m_DissolvePhase = new float[GlobalVariables.kReplayFixUpdateLength];

	private void Awake()
	{
		m_Object = GetComponent<ProjectileSimulationPoolObject>();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer || m_Object == null)
		{
			Object.Destroy(this);
		}
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		if (!(SingletonMonoBehaviour<ReplayManager>.singleton == null))
		{
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				m_Object.SetDissolveRatioPhase(m_DissolvePhase[SingletonMonoBehaviour<ReplayManager>.singleton.replayCurIdx]);
			}
			else
			{
				m_DissolvePhase[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx] = m_Object.dissolvePhase;
			}
		}
	}

	void ReplayManager.IIsReplayingChangedCallback.OnIsReplayingChanged(bool isReplaying)
	{
		if (!isReplaying)
		{
			m_Object.SetDissolveRatioPhase(m_DissolvePhase[SingletonMonoBehaviour<ReplayManager>.singleton.recordIdx]);
		}
	}
}
