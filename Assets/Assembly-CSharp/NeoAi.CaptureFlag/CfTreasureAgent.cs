using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class CfTreasureAgent : Agent, ICfTreasureContext, IEqualityComparer<CfTreasureAgent>
{
	protected static int s_TreasureIdGen = 0;

	protected static object s_TreasureIdLock = new object();

	protected TreasureDescriptor m_Desc = new TreasureDescriptor();

	public HashSet<CfTreasureAgent> siblings = new HashSet<CfTreasureAgent>();

	public ShoppingBag root;

	protected ShoppingBag m_ShoppingBag = null;

	public TreasureDescriptor Desc => m_Desc;

	public Transform GetSolidTransform()
	{
		return base.transform;
	}

	int ICfTreasureContext.GetId()
	{
		return m_Desc.Id;
	}

	Vector3 ICfTreasureContext.GetPosition()
	{
		return m_Desc.Position;
	}

	Vector3 ICfTreasureContext.GetForward()
	{
		return m_Desc.Forward;
	}

	Vector3 ICfTreasureContext.GetClosestPointOnBound(Vector3 pos)
	{
		return m_Desc.GetClosestPointOnBound(pos);
	}

	ShoppingBag ICfTreasureContext.GetRootBag()
	{
		return root;
	}

	bool ICfTreasureContext.IsGrabbedBy(ref List<ICfPlayerContext> owners)
	{
		owners.Clear();
		for (int i = 0; i < m_Desc.Owners.Count; i++)
		{
			ICfPlayerContext item = m_Desc.Owners.ElementAt(i);
			owners.Add(item);
		}
		return m_Desc.Owners.Count > 0;
	}

	bool ICfTreasureContext.IsGrabbedBy(ICfPlayerContext player)
	{
		for (int i = 0; i < m_Desc.Owners.Count; i++)
		{
			ICfPlayerContext cfPlayerContext = m_Desc.Owners.ElementAt(i);
			if (cfPlayerContext.GetNativeContext().GetId() == player.GetNativeContext().GetId())
			{
				return true;
			}
		}
		return false;
	}

	bool ICfTreasureContext.IsGrabbedByTeammates(ICfPlayerContext player)
	{
		for (int i = 0; i < m_Desc.Owners.Count; i++)
		{
			ICfPlayerContext cfPlayerContext = m_Desc.Owners.ElementAt(i);
			if (cfPlayerContext.GetNativeContext().GetId() != player.GetNativeContext().GetId() && cfPlayerContext.GetNativeContext().GetTeamId() == player.GetNativeContext().GetTeamId())
			{
				return true;
			}
		}
		return false;
	}

	bool ICfTreasureContext.IsGrabbedByEnemies(ICfPlayerContext player)
	{
		for (int i = 0; i < m_Desc.Owners.Count; i++)
		{
			ICfPlayerContext cfPlayerContext = m_Desc.Owners.ElementAt(i);
			if (cfPlayerContext.GetNativeContext().GetTeamId() != player.GetNativeContext().GetTeamId())
			{
				return true;
			}
		}
		return false;
	}

	bool ICfTreasureContext.IsGrabbed()
	{
		return m_Desc.Owners != null && m_Desc.Owners.Count > 0;
	}

	float ICfTreasureContext.Radius()
	{
		return 1f;
	}

	float ICfTreasureContext.Assessment()
	{
		return m_Desc.Assessment;
	}

	protected new virtual void Awake()
	{
		lock (s_TreasureIdLock)
		{
			m_Desc.Id = s_TreasureIdGen++;
		}
	}

	public virtual void OnTreasureEquipped(ICfPlayerContext player)
	{
		bool flag = false;
		foreach (CfTreasureAgent sibling in siblings)
		{
			for (int i = 0; i < sibling.m_Desc.Owners.Count; i++)
			{
				ICfPlayerContext cfPlayerContext = sibling.m_Desc.Owners.ElementAt(i);
				if (cfPlayerContext.GetNativeContext().GetId() == player.GetNativeContext().GetId())
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			return;
		}
		foreach (CfTreasureAgent sibling2 in siblings)
		{
			sibling2.m_Desc.Owners.Add(player);
		}
		Debug.LogWarning("OnTreasureEquipped " + base.gameObject.name + " by " + player.GetNativeContext().IsAi());
	}

	public virtual void OnTreasureAbandoned(ICfPlayerContext player)
	{
		int num = -1;
		for (int i = 0; i < m_Desc.Owners.Count; i++)
		{
			ICfPlayerContext cfPlayerContext = m_Desc.Owners.ElementAt(i);
			if (cfPlayerContext.GetNativeContext().GetId() == player.GetNativeContext().GetId())
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return;
		}
		foreach (CfTreasureAgent sibling in siblings)
		{
			sibling.m_Desc.Owners.RemoveAt(num);
		}
		Debug.LogWarning("OnTreasureAbandoned " + base.gameObject.name + " by " + player.GetNativeContext().IsAi());
	}

	public virtual void Sync()
	{
		if (m_ShoppingBag == null)
		{
			m_ShoppingBag = GetComponent<ShoppingBagChild>().rootBag;
		}
		if (!(m_ShoppingBag == null))
		{
			m_Desc.Assessment = (float)m_ShoppingBag.point / (float)siblings.Count;
			m_Desc.Position = base.transform.position;
			m_Desc.Forward = base.transform.forward;
			m_Desc.bounds = GetComponent<Collider>().bounds;
		}
	}

	public bool Equals(CfTreasureAgent x, CfTreasureAgent y)
	{
		return x.Desc.Id == y.Desc.Id;
	}

	public int GetHashCode(CfTreasureAgent obj)
	{
		return obj.Desc.Id;
	}
}
