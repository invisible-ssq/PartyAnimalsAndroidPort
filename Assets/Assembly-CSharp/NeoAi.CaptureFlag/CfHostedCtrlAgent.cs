using System;
using Character;
using NeoAi.BehaviorTree;
using Pathfinding;
using UnityEngine;

namespace NeoAi.CaptureFlag;

[RequireComponent(typeof(NeoPath))]
public class CfHostedCtrlAgent : HostedCtrlPlayerAgent, ICfPlayerContext
{
	protected CfBaseCampAgent m_CampAgent = null;

	protected CfBaseCampAgent m_EnemyCampAgent = null;

	protected CfOpenHatchAgent m_OpenHatchAgent = null;

	private Profession m_Profession;

	public Profession Profession => m_Profession;

	protected override void OnHandGrabGameObjModified(GameObject cur, GameObject pre, GrabPos pos)
	{
		OnHandGrabGameObjModified_Treasure(cur, pre, pos);
	}

	protected void OnHandGrabGameObjModified_Treasure(GameObject cur, GameObject pre, GrabPos pos)
	{
		CfTreasureAgent cfTreasureAgent = null;
		if (pre != null)
		{
			CfTreasureAgent component = pre.GetComponent<CfTreasureAgent>();
			if (component != null)
			{
				GameObject gameObject = OtherHandGrabObject(pos);
				cfTreasureAgent = ((gameObject != null) ? gameObject.GetComponent<CfTreasureAgent>() : null);
				if (cfTreasureAgent == null || cfTreasureAgent != component)
				{
					component.OnTreasureAbandoned(this);
				}
			}
		}
		if (cur != null)
		{
			CfTreasureAgent component2 = cur.GetComponent<CfTreasureAgent>();
			if (component2 != null && cfTreasureAgent != component2)
			{
				component2.OnTreasureEquipped(this);
			}
		}
	}

	public ICfBaseCampContext GetMyCampContext()
	{
		return m_CampAgent;
	}

	public ICfBaseCampContext GetEnemyCampContext()
	{
		return m_EnemyCampAgent;
	}

	public ICfOpenHatchContext GetMyOpenHatchContext()
	{
		return m_OpenHatchAgent;
	}

	public Zone GetCurrentDestZone()
	{
		return Zone.None;
	}

	public Zone[] GetMyTransportingZones()
	{
		return null;
	}

	public IPlayerContext GetNativeContext()
	{
		return this;
	}

	public INormalizedUtility GetNativeUti()
	{
		return this;
	}

	public Profession GetProfession()
	{
		return Profession;
	}

	public ICfTreasureContext GetGrabbedTreasure()
	{
		CfTreasureAgent cfTreasureAgent = null;
		CfTreasureAgent cfTreasureAgent2 = null;
		if (base.LeftHandGrabObject != null)
		{
			cfTreasureAgent = base.LeftHandGrabObject.GetComponent<CfTreasureAgent>();
		}
		if (cfTreasureAgent != null)
		{
			return cfTreasureAgent;
		}
		if (base.RightHandGrabObject != null)
		{
			cfTreasureAgent2 = base.RightHandGrabObject.GetComponent<CfTreasureAgent>();
		}
		if (cfTreasureAgent2 != null)
		{
			return cfTreasureAgent2;
		}
		return null;
	}

	public bool IsAttacking(ICfPlayerContext target)
	{
		return false;
	}

	public bool IsGrabbing(ICfTreasureContext target)
	{
		if (base.LeftHandGrabObject == null || base.RightHandGrabObject == null)
		{
			return false;
		}
		return (base.LeftHandGrabObject.transform.position - target.GetPosition()).sqrMagnitude < 0.1f || (base.RightHandGrabObject.transform.position - target.GetPosition()).sqrMagnitude < 0.1f;
	}

	public bool IsGrabbingBothHands(ICfTreasureContext target)
	{
		if (base.LeftHandGrabObject == null || base.RightHandGrabObject == null)
		{
			return false;
		}
		if (base.LeftHandGrabObject != base.RightHandGrabObject)
		{
			return false;
		}
		return (base.LeftHandGrabObject.transform.position - target.GetPosition()).sqrMagnitude < 0.1f;
	}

	public bool IsGrabbingDifferentObj()
	{
		if (base.LeftHandGrabObject == null || base.RightHandGrabObject == null)
		{
			return false;
		}
		if (base.LeftHandGrabObject == base.RightHandGrabObject)
		{
			return false;
		}
		return true;
	}

	public bool IsGrabbingObjs()
	{
		return base.LeftHandGrabObject != null || base.RightHandGrabObject != null;
	}

	public bool IsGuarding(ICfPlayerContext target)
	{
		return (GetPosition() - target.GetNativeContext().GetPosition()).sqrMagnitude < 64f && !IsEnemy(target.GetNativeContext());
	}

	public bool IsGuarding(Vector3 target)
	{
		return false;
	}

	public bool IsOpenHatchGrabbed()
	{
		bool flag = false;
		bool flag2 = false;
		if (base.LeftHandGrabObject != null)
		{
			flag = base.LeftHandGrabObject.transform.tag == "OpenHatch";
		}
		if (base.RightHandGrabObject != null)
		{
			flag2 = base.RightHandGrabObject.transform.tag == "OpenHatch";
		}
		return flag || flag2;
	}

	public bool IsTreasureGrabbed()
	{
		ShoppingBagChild shoppingBagChild = null;
		ShoppingBagChild shoppingBagChild2 = null;
		if (base.LeftHandGrabObject != null)
		{
			shoppingBagChild = base.LeftHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		if (base.RightHandGrabObject != null)
		{
			shoppingBagChild2 = base.RightHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		return shoppingBagChild != null || shoppingBagChild2 != null;
	}

	public bool IsTwoTreasureGrabbed()
	{
		ShoppingBagChild shoppingBagChild = null;
		ShoppingBagChild shoppingBagChild2 = null;
		if (base.LeftHandGrabObject != null)
		{
			shoppingBagChild = base.LeftHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		if (base.RightHandGrabObject != null)
		{
			shoppingBagChild2 = base.RightHandGrabObject.GetComponent<ShoppingBagChild>();
		}
		return shoppingBagChild != null && shoppingBagChild2 != null;
	}

	public override void EnterScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterEnter)
	{
		base.EnterScene(mainController, sceneController, afterEnter);
		CfSceneController cfSceneController = sceneController as CfSceneController;
		if (cfSceneController == null)
		{
			throw new Exception("CfSceneController type error");
		}
		m_CampAgent = cfSceneController.GetCampContext(CfSceneController.GetCampZoneByTeamId(GetTeamId())) as CfBaseCampAgent;
		m_OpenHatchAgent = cfSceneController.GetOpenHatchByTeamId(GetTeamId()) as CfOpenHatchAgent;
	}

	public override void ExitScene(MainController mainController, AiSceneController sceneController, Action<PlayerDescriptor> afterExit)
	{
		base.ExitScene(mainController, sceneController, afterExit);
	}
}
