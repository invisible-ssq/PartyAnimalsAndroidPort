using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

public abstract class TacticalGroup : Action
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The leader to follow. If null then the current agent will lead")]
	public SharedGameObject leader;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("Specifies the group index of the leader behavior tree. This is not necessary if there is only one behavior tree on the leader")]
	public SharedInt leaderGroupIndex;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The objects to attack. If blank the targetTag will be used")]
	public SharedGameObjectList targetGroup;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the objects to attack. Will be used if targetGroup has no elements")]
	public SharedString targetTag;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of time to wait until the group starts to form")]
	public SharedFloat waitTime = 0f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The raycast offset relative to the pivot position")]
	public SharedVector3 attackOffset;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The target raycast offset relative to the pivot position")]
	public SharedVector3 targetOffset;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("Should the target bone be used?")]
	public SharedBool useTargetBone;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The target's bone if the target is a humanoid")]
	public HumanBodyBones targetBone;

	private bool sendListenerEvent;

	private TaskStatus runStatus;

	private GameObject prevLeader;

	protected List<Behavior> formationTrees;

	protected TacticalAgent tacticalAgent;

	protected List<Transform> agents;

	protected int formationIndex = -1;

	protected bool started;

	protected bool canAttack;

	private List<bool> agentsReady = new List<bool>();

	protected Behavior leaderTree;

	protected List<IDamageable> targets = new List<IDamageable>();

	protected List<Transform> targetTransforms = new List<Transform>();

	public override void OnAwake()
	{
		base.Owner.RegisterEvent<Behavior>("StartListeningForOrders", StartListeningForOrders);
		base.Owner.RegisterEvent<Behavior>("StopListeningToOrders", StopListeningToOrders);
		base.Owner.RegisterEvent<int>("FormationUpdated", FormationUpdated);
		base.Owner.RegisterEvent<Behavior, int>("AddAgentToGroup", AddAgentToGroup);
		base.Owner.RegisterEvent<int, bool>("UpdateInPosition", UpdateInPosition);
		base.Owner.RegisterEvent<Transform, IDamageable>("AddTarget", AddTarget);
		base.Owner.RegisterEvent<bool>("Attack", Attack);
		base.Owner.RegisterEvent<bool>("SendAttackEvent", SendAttackEvent);
		base.Owner.RegisterEvent<TaskStatus>("OrdersFinished", OrdersFinished);
	}

	public override void OnStart()
	{
		UpdateLeader();
		canAttack = false;
		runStatus = TaskStatus.Running;
	}

	private void UpdateLeader()
	{
		if (leader.Value == null)
		{
			formationIndex = 0;
			AddAgentToGroup(base.Owner, 0);
			FormationUpdated(0);
		}
		else
		{
			Behavior[] components = leader.Value.GetComponents<Behavior>();
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == leaderGroupIndex.Value)
					{
						leaderTree = components[i];
						break;
					}
				}
			}
			else if (components.Length == 1)
			{
				leaderTree = components[0];
			}
			if (leaderTree != null)
			{
				sendListenerEvent = true;
			}
		}
		canAttack = false;
		prevLeader = leader.Value;
		if (waitTime.Value == 0f)
		{
			StartGroup();
		}
		else
		{
			StartCoroutine(WaitForGroup());
		}
	}

	private IEnumerator WaitForGroup()
	{
		yield return new WaitForSeconds(waitTime.Value);
		StartGroup();
	}

	protected virtual void StartGroup()
	{
		started = true;
		targets.Clear();
		targetTransforms.Clear();
		if (!(leader.Value == null))
		{
			return;
		}
		if (targetGroup.Value.Count > 0)
		{
			for (int i = 0; i < targetGroup.Value.Count; i++)
			{
				if (targetGroup.Value[i].GetComponentInParent(typeof(IDamageable)) is IDamageable damageable)
				{
					AddTarget(targetGroup.Value[i].transform, damageable);
				}
			}
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(targetTag.Value);
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].GetComponentInParent(typeof(IDamageable)) is IDamageable damageable2)
				{
					AddTarget(array[j].transform, damageable2);
				}
			}
		}
		if (targets.Count == 0)
		{
			Debug.LogError("Error: no target GameObjects have been found. Ensure your targets implement the IDamageable interface.");
		}
	}

	private void AddTarget(Transform target, IDamageable damageable)
	{
		targets.Add(damageable);
		targetTransforms.Add(target);
	}

	protected void StartListeningForOrders(Behavior agent)
	{
		if (runStatus == TaskStatus.Running)
		{
			if (prevLeader != leader.Value)
			{
				EndFormation();
				UpdateLeader();
			}
			AddAgentToGroup(agent, agents.Count);
		}
	}

	protected virtual void AddAgentToGroup(Behavior agent, int index)
	{
		if (leader.Value == null)
		{
			if (formationTrees == null)
			{
				formationTrees = new List<Behavior>();
				agentsReady = new List<bool>();
			}
			for (int i = 0; i < formationTrees.Count; i++)
			{
				agent.SendEvent("AddAgentToGroup", formationTrees[i], i);
			}
			if (agent != base.Owner)
			{
				for (int j = 0; j < targets.Count; j++)
				{
					agent.SendEvent("AddTarget", targetTransforms[j], targets[j]);
				}
			}
			formationTrees.Insert(index, agent);
			agentsReady.Insert(index, item: false);
			for (int k = 1; k < formationTrees.Count; k++)
			{
				formationTrees[k].SendEvent("AddAgentToGroup", formationTrees[index], index);
				formationTrees[k].SendEvent("FormationUpdated", k);
			}
		}
		else
		{
			sendListenerEvent = false;
		}
		if (agents == null)
		{
			agents = new List<Transform>();
		}
		agents.Insert(index, agent.transform);
	}

	protected void UpdateInPosition(int index, bool inPosition)
	{
		if (runStatus != TaskStatus.Running)
		{
			return;
		}
		agentsReady[index] = inPosition;
		bool flag = inPosition;
		for (int i = 0; i < agentsReady.Count; i++)
		{
			if (agentsReady[i] != inPosition)
			{
				flag = !inPosition;
				break;
			}
		}
		if (flag == inPosition)
		{
			SendAttackEvent(inPosition);
		}
	}

	protected void SendAttackEvent(bool attack)
	{
		for (int i = 0; i < formationTrees.Count; i++)
		{
			formationTrees[i].SendEvent("Attack", attack);
		}
	}

	private void Attack(bool attack)
	{
		canAttack = attack;
	}

	public override TaskStatus OnUpdate()
	{
		if (prevLeader != leader.Value)
		{
			EndFormation();
			UpdateLeader();
		}
		if (sendListenerEvent)
		{
			leaderTree.SendEvent("StartListeningForOrders", base.Owner);
			return runStatus;
		}
		if (formationIndex == -1)
		{
			return TaskStatus.Running;
		}
		for (int num = targets.Count - 1; num > -1; num--)
		{
			if (!targets[num].IsAlive())
			{
				targets.RemoveAt(num);
				targetTransforms.RemoveAt(num);
			}
		}
		if (targets.Count == 0)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	protected virtual void FormationUpdated(int index)
	{
		formationIndex = index;
	}

	private void OrdersFinished(TaskStatus status)
	{
		runStatus = status;
	}

	protected Vector3 CenterAttackPosition()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < targetTransforms.Count; i++)
		{
			zero += targetTransforms[i].position;
		}
		return zero / targetTransforms.Count;
	}

	protected Quaternion CenterAttackRotation(Vector3 centerPosition)
	{
		Transform transform = ((leader.Value != null) ? leader.Value.transform : base.transform);
		Vector3 forward = transform.position - centerPosition;
		forward.y = 0f;
		return Quaternion.LookRotation(forward);
	}

	protected Quaternion ReverseCenterAttackRotation(Vector3 centerPosition)
	{
		Transform transform = ((leader.Value != null) ? leader.Value.transform : base.transform);
		Vector3 forward = centerPosition - transform.position;
		forward.y = 0f;
		return Quaternion.LookRotation(forward);
	}

	protected void ClosestTarget(Transform agentTransform, ref Transform targetTransform, ref IDamageable targetDamagable)
	{
		float num = float.MaxValue;
		float num2 = 0f;
		for (int num3 = targetTransforms.Count - 1; num3 > -1; num3--)
		{
			if (targets[num3].IsAlive())
			{
				if ((num2 = (targetTransforms[num3].position - agentTransform.position).sqrMagnitude) < num)
				{
					num = num2;
					targetTransform = targetTransforms[num3];
					targetDamagable = targets[num3];
				}
			}
			else
			{
				targets.RemoveAt(num3);
				targetTransforms.RemoveAt(num3);
			}
		}
	}

	protected void FindAttackTarget()
	{
		if (!(tacticalAgent.TargetTransform == null) && tacticalAgent.TargetDamagable.IsAlive())
		{
			return;
		}
		Transform targetTransform = null;
		IDamageable targetDamagable = null;
		ClosestTarget(transform, ref targetTransform, ref targetDamagable);
		Animator component;
		if (useTargetBone.Value && (component = targetTransform.GetComponent<Animator>()) != null)
		{
			Transform boneTransform = component.GetBoneTransform(targetBone);
			if (boneTransform != null)
			{
				targetTransform = boneTransform;
			}
		}
		tacticalAgent.TargetTransform = targetTransform;
		tacticalAgent.TargetDamagable = targetDamagable;
	}

	protected bool MoveToAttackPosition()
	{
		FindAttackTarget();
		if (tacticalAgent.TargetTransform == null)
		{
			return false;
		}
		if (!tacticalAgent.CanSeeTarget() || Vector3.Distance(tacticalAgent.TargetTransform.position, transform.position) > tacticalAgent.AttackAgent.AttackDistance())
		{
			tacticalAgent.SetDestination(tacticalAgent.TargetTransform.position);
			tacticalAgent.UpdateRotation(update: true);
			tacticalAgent.AttackPosition = true;
			return false;
		}
		tacticalAgent.Stop();
		return tacticalAgent.RotateTowardsPosition(tacticalAgent.TargetTransform.position);
	}

	public override void OnEnd()
	{
		EndFormation();
	}

	private void EndFormation()
	{
		if (formationTrees != null)
		{
			if (runStatus == TaskStatus.Running)
			{
				runStatus = TaskStatus.Failure;
			}
			for (int i = 0; i < formationTrees.Count; i++)
			{
				formationTrees[i].SendEvent("OrdersFinished", runStatus);
			}
			formationTrees.Clear();
			agentsReady.Clear();
		}
		else if (leaderTree != null)
		{
			leaderTree.SendEvent("StopListeningToOrders", base.Owner);
		}
		if (tacticalAgent != null)
		{
			tacticalAgent.UpdateRotation(update: true);
		}
		formationIndex = -1;
		if (agents != null)
		{
			agents.Clear();
		}
	}

	protected void StopListeningToOrders(Behavior agent)
	{
		if (runStatus == TaskStatus.Running)
		{
			RemoveAgentFromGroup(agent);
		}
	}

	protected virtual int RemoveAgentFromGroup(Behavior agent)
	{
		Transform transform = agent.transform;
		for (int num = agents.Count - 1; num >= 0; num--)
		{
			if (agents[num] == transform)
			{
				if (prevLeader == null)
				{
					formationTrees.RemoveAt(num);
					agentsReady.RemoveAt(num);
					for (int i = 1; i < formationTrees.Count; i++)
					{
						formationTrees[i].SendEvent("StopListeningToOrders", agent);
						formationTrees[i].SendEvent("FormationUpdated", i);
					}
				}
				agents.RemoveAt(num);
				return num;
			}
		}
		return -1;
	}

	public override void OnBehaviorComplete()
	{
		base.Owner.UnregisterEvent<Behavior>("StartListeningForOrders", StartListeningForOrders);
		base.Owner.UnregisterEvent<Behavior>("StopListeningToOrders", StopListeningToOrders);
		base.Owner.UnregisterEvent<int>("FormationUpdated", FormationUpdated);
		base.Owner.UnregisterEvent<Behavior, int>("AddAgentToGroup", AddAgentToGroup);
		base.Owner.UnregisterEvent<int, bool>("UpdateInPosition", UpdateInPosition);
		base.Owner.UnregisterEvent<Transform, IDamageable>("AddTarget", AddTarget);
		base.Owner.UnregisterEvent<bool>("Attack", Attack);
		base.Owner.UnregisterEvent<bool>("SendAttackEvent", SendAttackEvent);
		base.Owner.UnregisterEvent<TaskStatus>("OrdersFinished", OrdersFinished);
	}

	public override void OnReset()
	{
		targetGroup = null;
		targetTag = "";
		waitTime = 0f;
	}

	protected static Vector3 TransformPoint(Vector3 worldPosition, Vector3 localOffset, Quaternion rotation)
	{
		return worldPosition + rotation * localOffset;
	}

	protected static Vector3 InverseTransformPoint(Vector3 position1, Vector3 position2, Quaternion rotation)
	{
		return Quaternion.Inverse(rotation) * (position1 - position2);
	}
}
