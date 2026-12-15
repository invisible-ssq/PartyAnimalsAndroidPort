using UnityEngine;

public class DeceleratorEffectManager : MonoBehaviour
{
	private TrainGameSceneReference m_TrainGameSceneReference;

	private TrainBrakeSystem m_TrainBrakeSystemTeam1;

	private TrainBrakeSystem m_TrainBrakeSystemTeam2;

	private DeceleratorEffect m_DeceleratorEffectTeam1;

	private DeceleratorEffect m_DeceleratorEffectTeam2;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		if (m_TrainGameSceneReference == null)
		{
			m_TrainGameSceneReference = SingletonMonoBehaviour<GameControllerUtility>.singleton.baseGameSceneReference as TrainGameSceneReference;
		}
		if (m_TrainGameSceneReference != null)
		{
			m_TrainBrakeSystemTeam1 = m_TrainGameSceneReference.trainBrakeSystemTeam1;
			m_TrainBrakeSystemTeam2 = m_TrainGameSceneReference.trainBrakeSystemTeam2;
		}
		if (m_TrainBrakeSystemTeam1 != null)
		{
			if (m_TrainBrakeSystemTeam1.isBraking)
			{
				if (m_DeceleratorEffectTeam1 == null)
				{
					GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("DeceleratorEffect", "DeceleratorEffect", "DeceleratorEffect", m_TrainGameSceneReference.train1Transform);
					m_DeceleratorEffectTeam1 = gameObject.GetComponent<DeceleratorEffect>();
				}
				m_DeceleratorEffectTeam1.Play();
			}
			else if (m_DeceleratorEffectTeam1 != null)
			{
				m_DeceleratorEffectTeam1.Stop();
			}
		}
		if (!(m_TrainBrakeSystemTeam2 != null))
		{
			return;
		}
		if (m_TrainBrakeSystemTeam2.isBraking)
		{
			if (m_DeceleratorEffectTeam2 == null)
			{
				GameObject gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("DeceleratorEffect", "DeceleratorEffect", "DeceleratorEffect", m_TrainGameSceneReference.train2Transform);
				m_DeceleratorEffectTeam2 = gameObject2.GetComponent<DeceleratorEffect>();
			}
			m_DeceleratorEffectTeam2.Play();
		}
		else if (m_DeceleratorEffectTeam2 != null)
		{
			m_DeceleratorEffectTeam2.Stop();
		}
	}
}
