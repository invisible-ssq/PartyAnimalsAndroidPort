using Replay;
using UnityEngine;

namespace Recreate.Scripts.Network.Entities;

public class DetachedAnimatorNetworkEntity : DetachedBaseNetworkEntity
{
	public AnimatorNetworkHelper animatorNetworkHelper;

	private Animator m_Animator;

	private AnimatorStateInfo m_StateInfo;

	private IAnimatorState m_State;

	private float m_SmoothVelocity = 0f;

	public override void Attached()
	{
		base.Attached();
		m_State = (IAnimatorState)base.state;
		if (m_State == null)
		{
			Debug.LogError("[DetachedSceneObjectNetworkEntity] " + base.name + " has no state, have you attached a BoltEntity and assigned a state ?");
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<DetachedBaseReplayHelper>();
		}
	}

	protected void FixedUpdate()
	{
		if (m_Animator == null)
		{
			if (!m_IsAttached || animatorNetworkHelper == null)
			{
				return;
			}
			m_Animator = animatorNetworkHelper.animator;
		}
		m_StateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
		if (BoltNetwork.isServer)
		{
			if (!m_StateInfo.IsName(m_State.StateName))
			{
				m_State.StateName = GetCurrentStateName();
			}
			m_State.PlaybackTime = (int)(m_StateInfo.normalizedTime * 1000f) % 1000;
		}
		else if (BoltNetwork.isClient && !m_StopSync)
		{
			float num = (float)m_State.PlaybackTime / 1000f;
			float num2 = m_StateInfo.normalizedTime % 1f;
			if (num < num2)
			{
				num += 1f;
			}
			float normalizedTime = Mathf.SmoothDamp(num2, num, ref m_SmoothVelocity, Time.fixedDeltaTime * 2f);
			m_Animator.Play(m_State.StateName, 0, normalizedTime);
		}
	}

	protected override void OnMateFoundOnClient()
	{
		animatorNetworkHelper = base.mate.GetComponent<AnimatorNetworkHelper>();
		animatorNetworkHelper.animator.speed = 0f;
		base.helper = animatorNetworkHelper;
	}

	private string GetCurrentStateName()
	{
		foreach (string stateName in animatorNetworkHelper.stateNames)
		{
			if (m_StateInfo.IsName(stateName))
			{
				return stateName;
			}
		}
		return string.Empty;
	}
}
