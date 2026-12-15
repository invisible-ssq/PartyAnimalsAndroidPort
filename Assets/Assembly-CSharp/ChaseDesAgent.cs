using RecreateMLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class ChaseDesAgent : PartyAnimalsAgent
{
	public readonly CloseToPosUtil closeToEnemyUtil = new CloseToPosUtil();

	protected virtual void FixedUpdate()
	{
		if (!(base.mainController == null) && !(base.mainControllerDes == null))
		{
			closeToEnemyUtil.desPos = base.mainControllerDes.rigidbodyHipTransform.position;
			closeToEnemyUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num = closeToEnemyUtil.Tick();
			if (closeToEnemyUtil.inited)
			{
				AddReward(num / closeToEnemyUtil.totalDistance);
			}
		}
	}

	public override void Heuristic(in ActionBuffers actionBuffers)
	{
		ActionSegment<int> discreteActions = actionBuffers.DiscreteActions;
		if (base.mainController.inputData.moveX > 0.5f)
		{
			discreteActions[0] = 2;
		}
		else if (base.mainController.inputData.moveX < -0.5f)
		{
			discreteActions[0] = 1;
		}
		else
		{
			discreteActions[0] = 0;
		}
		if (base.mainController.inputData.moveY > 0.5f)
		{
			discreteActions[1] = 2;
		}
		else if (base.mainController.inputData.moveY < -0.5f)
		{
			discreteActions[1] = 1;
		}
		else
		{
			discreteActions[1] = 0;
		}
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		sensor.AddObservation(closeToEnemyUtil.currentNormalizedDir);
	}
}
