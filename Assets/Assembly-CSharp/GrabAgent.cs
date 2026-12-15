using Character;
using RecreateMLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class GrabAgent : ChaseDesAgent
{
	public readonly CloseToPosUtil enemyToDeadZoneUtil = new CloseToPosUtil();

	public override AgentType agentType => AgentType.Grab;

	public bool isGrabbingCharacter { get; private set; }

	public Vector2 selfToDeadZoneOffsetXZ { get; private set; }

	public Vector3 throwDesPosition { get; private set; }

	protected override void FixedUpdate()
	{
		if (base.mainController == null || base.mainControllerDes == null)
		{
			return;
		}
		BaseAgentTrainer.ZoneResult zoneResult = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainController.rigidbodyHipTransform.position);
		selfToDeadZoneOffsetXZ = (zoneResult.isInZone ? Vector2.zero : new Vector2(zoneResult.offset.x, zoneResult.offset.z));
		GameObject objectGrabbedByLeftHand = base.mainController.physicCharacterController.ObjectGrabbedByLeftHand;
		GameObject objectGrabbedByRightHand = base.mainController.physicCharacterController.ObjectGrabbedByRightHand;
		bool flag = false;
		if (objectGrabbedByLeftHand != null && objectGrabbedByRightHand != null)
		{
			Transform parent = objectGrabbedByLeftHand.transform.parent;
			Transform parent2 = objectGrabbedByRightHand.transform.parent;
			if (parent != null && parent2 != null && parent == parent2)
			{
				MainController component = parent.GetComponent<MainController>();
				if (component != null)
				{
					flag = true;
				}
			}
		}
		BaseAgentTrainer.ZoneResult zoneResult2 = base.baseAgentTrainer.GetZoneResult("DeadZone", base.mainControllerDes.rigidbodyHipTransform.position);
		if (flag && !enemyToDeadZoneUtil.inited && !zoneResult2.isInZone)
		{
			float magnitude = zoneResult2.offset.magnitude;
			enemyToDeadZoneUtil.Init(magnitude);
			if (magnitude < 0.01f)
			{
				Debug.LogError($"[GrabAgent] FixedUpdate magnitude:{magnitude}");
				Debug.LogError($"[GrabAgent] FixedUpdate grabAgent.mainControllerDes.rigidbodyHipTransform.position:{base.mainControllerDes.rigidbodyHipTransform.position}");
				Debug.LogError($"[GrabAgent] FixedUpdate offset:{zoneResult2.offset}");
			}
		}
		isGrabbingCharacter = flag;
		throwDesPosition = base.mainControllerDes.rigidbodyHipTransform.position;
		if (enemyToDeadZoneUtil.totalDistance != float.MaxValue)
		{
			throwDesPosition += zoneResult2.offset;
		}
		if (isGrabbingCharacter)
		{
			enemyToDeadZoneUtil.desPos = throwDesPosition;
			enemyToDeadZoneUtil.selfPos = base.mainControllerDes.rigidbodyHipTransform.position;
			float num = enemyToDeadZoneUtil.Tick();
			if (enemyToDeadZoneUtil.inited)
			{
				AddReward(num / enemyToDeadZoneUtil.totalDistance);
			}
		}
		else
		{
			closeToEnemyUtil.desPos = base.mainControllerDes.rigidbodyHipTransform.position;
			closeToEnemyUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num2 = closeToEnemyUtil.Tick();
			if (closeToEnemyUtil.inited)
			{
				AddReward(num2 / closeToEnemyUtil.totalDistance);
			}
		}
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		base.Heuristic(in actionBuffers);
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		discreteActions[2] = (base.mainController.inputData.run ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.grab ? 1 : 0);
		discreteActions[4] = (base.mainController.inputData.punch ? 1 : 0);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		base.CollectObservations(sensor);
		sensor.AddObservation((closeToEnemyUtil.currentDistance < 1f) ? 1 : 0);
		sensor.AddObservation(isGrabbingCharacter);
		if (isGrabbingCharacter)
		{
			sensor.AddObservation(new Vector2(enemyToDeadZoneUtil.currentNormalizedDir.x, enemyToDeadZoneUtil.currentNormalizedDir.z).normalized);
			sensor.AddObservation((enemyToDeadZoneUtil.currentDistance < 1f) ? 1 : 0);
		}
		else
		{
			sensor.AddObservation(Vector2.zero);
			sensor.AddObservation(0);
		}
		sensor.AddObservation(selfToDeadZoneOffsetXZ);
	}
}
