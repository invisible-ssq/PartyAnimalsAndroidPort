using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

public abstract class WeaponAgent : Agent, IWeaponContext
{
	private static HashSet<IWeaponAgentCallbacks> s_WeaponCallbackses = new HashSet<IWeaponAgentCallbacks>();

	public Transform firstGrabTranform;

	protected static int s_WeaponIdGen = 0;

	protected static object s_WeaponIdLock = new object();

	protected WeaponDescriptor m_Desc = null;

	protected IPlayerContext m_Owner = null;

	protected Coroutine m_Checker = null;

	protected const float s_NavNodeCounterGap = 1f;

	protected float m_NavNodeCounterGap = 1f;

	protected TriangleMeshNode m_NavNode = null;

	private WaitForSeconds m_WaitForOneSecond = new WaitForSeconds(1f);

	public WeaponDescriptor Desc => m_Desc;

	public TriangleMeshNode NavNode => m_NavNode;

	public static void AddWeaponAgentCallback(IWeaponAgentCallbacks callbacks)
	{
		s_WeaponCallbackses.Add(callbacks);
	}

	public static void RemoveWeaponAgentCallback(IWeaponAgentCallbacks callbacks)
	{
		s_WeaponCallbackses.Remove(callbacks);
	}

	public virtual Vector3 GetPosition()
	{
		return firstGrabTranform.position;
	}

	public virtual Vector3 GetTowards()
	{
		return (firstGrabTranform == null) ? Vector3.zero : (firstGrabTranform.position - m_SelfTransform.position).normalized;
	}

	public int GetId()
	{
		return m_Desc.Id;
	}

	public float GetRange()
	{
		return m_Desc.Range;
	}

	public bool IsLongRangeWeapon()
	{
		return m_Desc.Range > 1f;
	}

	public bool IsInRange(Vector3 pos)
	{
		return (m_Desc.Position - pos).magnitude < m_Desc.Range;
	}

	public IPlayerContext GetOwner()
	{
		return m_Owner;
	}

	public bool IsGrabbedBy(IPlayerContext player)
	{
		return m_Owner == player;
	}

	public bool IsGrabbed()
	{
		return m_Owner != null;
	}

	public Transform GetSolidTransform()
	{
		return base.transform;
	}

	protected new virtual void Awake()
	{
		base.Awake();
		lock (s_WeaponIdLock)
		{
			m_Desc.Id = new AgentId(s_WeaponIdGen++);
		}
	}

	private void OnEnable()
	{
		m_Checker = StartCoroutine(InfiniteSync());
		foreach (IWeaponAgentCallbacks s_WeaponCallbackse in s_WeaponCallbackses)
		{
			s_WeaponCallbackse.OnWeaponAgentEnter(this);
		}
	}

	private void OnDisable()
	{
		StopCoroutine(m_Checker);
		foreach (IWeaponAgentCallbacks s_WeaponCallbackse in s_WeaponCallbackses)
		{
			s_WeaponCallbackse.OnWeaponAgentExit(this);
		}
	}

	protected virtual void Update()
	{
		if (m_NavNodeCounterGap > 0f)
		{
			m_NavNodeCounterGap -= Time.deltaTime;
			if (m_NavNodeCounterGap < 0f)
			{
				m_NavNodeCounterGap = 1f;
				HandleCounter_CalculateNavNode();
			}
		}
	}

	private IEnumerator InfiniteSync()
	{
		while (true)
		{
			yield return m_WaitForOneSecond;
			Sync();
		}
	}

	protected virtual void Sync()
	{
		m_Desc.Position = base.transform.position;
	}

	public virtual void OnWeaponAbandoned(PlayerAgent player)
	{
		m_Owner = null;
		m_Desc.Owner = null;
	}

	public virtual void OnWeaponEquipped(PlayerAgent player)
	{
		m_Owner = player;
		m_Desc.Owner = player.GetDesc();
	}

	protected void HandleCounter_CalculateNavNode()
	{
		if (!(AstarPath.active == null))
		{
			GraphNode node = AstarPath.active.GetNearest(GetPosition(), NNConstraint.ReadOnlyDefault).node;
			if (node != null && node is TriangleMeshNode)
			{
				m_NavNode = node as TriangleMeshNode;
			}
		}
	}
}
