using System;
using Character;
using ConfigData;

namespace NeoAi;

public class DeadMatchHostedCtrlAgent : HostedCtrlPlayerAgent, IDeadMatchDispositionContext
{
	protected AiDeathMatchDispositionConfig m_DispositionConfig = null;

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		m_DispositionConfig = UtilityAiConfig.GetAiDmdConfig(sceneController.SelectableScene, sceneController.SelcetableSceneGameMode, GetDisposition());
	}

	public float GetAttackPrefer()
	{
		if (m_DispositionConfig != null)
		{
			return m_DispositionConfig.attackPreferScale;
		}
		return 0f;
	}

	public float GetDeadZoneFleePrefer()
	{
		if (m_DispositionConfig != null)
		{
			return m_DispositionConfig.deadZonePreferScale;
		}
		return 0f;
	}

	public float GetFleePrefer()
	{
		if (m_DispositionConfig != null)
		{
			return m_DispositionConfig.fleePreferScale;
		}
		return 0f;
	}

	public float GetGrabWeaponPrefer()
	{
		if (m_DispositionConfig != null)
		{
			return m_DispositionConfig.grabWeaponPreferScale;
		}
		return 0f;
	}

	public float GetThrowPrefer()
	{
		if (m_DispositionConfig != null)
		{
			return m_DispositionConfig.throwPreferScale;
		}
		return 0f;
	}
}
