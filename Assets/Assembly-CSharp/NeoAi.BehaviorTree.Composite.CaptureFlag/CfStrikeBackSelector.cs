using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.Composite.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
internal class CfStrikeBackSelector : GuardingSelector
{
	private ICfSceneContext m_ICfSceneContext;

	private ICfPlayerContext m_ICfPlayerContext = null;

	protected List<ICfTreasureContext> m_ValidTreasures = new List<ICfTreasureContext>();

	protected bool m_ReCheckTreasure = false;

	protected ICfSceneContext curCfSceneContext
	{
		get
		{
			if (m_ICfSceneContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_ICfSceneContext = PlayerInterfacesWrapper.Value.GetComponent<CaptureFlagSceneContextWrapper>().CfContext;
			}
			return m_ICfSceneContext;
		}
	}

	protected ICfPlayerContext curCfPlayerContext
	{
		get
		{
			if (m_ICfPlayerContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_ICfPlayerContext = PlayerInterfacesWrapper.Value.GetComponent<CaptureFlagPlayerAiWrapper>().CfContext;
			}
			return m_ICfPlayerContext;
		}
	}

	protected override float Radius
	{
		get
		{
			if (m_ReCheckTreasure)
			{
				m_ValidTreasures.Clear();
				curCfSceneContext.GetValidTreasures(curCfPlayerContext, 1000f, m_ValidTreasures);
				m_ReCheckTreasure = false;
			}
			return radius + m_RadiusBouns + (5f - Mathf.Min(m_ValidTreasures.Count, 5f)) * 5f + (base.curPlayerContext.IsWeaponGrabbed() ? 30f : 0f);
		}
	}

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_CheckTreasureValid, 1f);
	}

	protected void HandleCounter_CheckTreasureValid()
	{
		m_ReCheckTreasure = true;
	}

	public override float GetUtility()
	{
		return base.GetUtility() + (base.curPlayerContext.IsWeaponGrabbed() ? 10f : 0f);
	}
}
