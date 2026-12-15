using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace RecreateMLAgents;

public sealed class GotoPosAgent : PartyAnimalsAgent
{
	public GameObject hipHitGo;

	public GameObject headHitGo;

	public readonly CloseToPosUtil closeToPosUtil = new CloseToPosUtil();

	private RaycastHit m_HipRaycastHit;

	private bool m_IsHipHit;

	private RaycastHit m_HeadRaycastHit;

	private bool m_IsHeadHit;

	private Vector2 m_HipToDesPosDirXZ;

	private float m_AngleBetweenCharacterForwardAndDesDir;

	private GotoPosAgentTrainer m_GotoPosAgentTrainer;

	public Vector3 desPos { get; set; }

	public override AgentType agentType => AgentType.GotoPos;

	private void FixedUpdate()
	{
		if (!(base.mainController == null))
		{
			if (m_GotoPosAgentTrainer == null)
			{
				m_GotoPosAgentTrainer = base.baseAgentTrainer as GotoPosAgentTrainer;
			}
			closeToPosUtil.desPos = desPos;
			closeToPosUtil.selfPos = base.mainController.rigidbodyHipTransform.position;
			float num = closeToPosUtil.Tick();
			if (closeToPosUtil.inited)
			{
				AddReward(num / closeToPosUtil.totalDistance);
			}
			m_HipToDesPosDirXZ = new Vector2(closeToPosUtil.currentNormalizedDir.x, closeToPosUtil.currentNormalizedDir.z);
			Vector2 normalized = m_HipToDesPosDirXZ.normalized;
			Vector2 normalized2 = new Vector2(0f - base.mainController.rigidbodyHipTransform.up.x, 0f - base.mainController.rigidbodyHipTransform.up.z).normalized;
			m_AngleBetweenCharacterForwardAndDesDir = Vector2.Dot(normalized, normalized2);
			int num2 = 1 << LayerMask.NameToLayer("Character");
			num2 = ~num2;
			Ray ray = new Ray(base.mainController.rigidbodyHipTransform.position, new Vector3(normalized.x, 0f, normalized.y));
			m_IsHipHit = Physics.Raycast(ray, out m_HipRaycastHit, 2f, num2);
			hipHitGo = (m_IsHipHit ? m_HipRaycastHit.collider.gameObject : null);
			ray = new Ray(base.mainController.rigidbodyHeadTransform.position, new Vector3(normalized.x, 0f, normalized.y));
			m_IsHeadHit = Physics.Raycast(ray, out m_HeadRaycastHit, 2f, num2);
			headHitGo = (m_IsHeadHit ? m_HeadRaycastHit.collider.gameObject : null);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		if (m_IsHipHit)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(m_HipRaycastHit.point, 0.2f);
		}
		if (base.mainController != null)
		{
			Gizmos.DrawLine(base.mainController.rigidbodyHipTransform.position, base.mainController.rigidbodyHipTransform.position + new Vector3(m_HipToDesPosDirXZ.x, 0f, m_HipToDesPosDirXZ.y));
		}
	}

	private void OnGUI()
	{
		GUI.color = Color.red;
		GUILayout.Label(m_IsHipHit ? m_HipRaycastHit.collider.gameObject.name : "null");
		GUILayout.Label(m_AngleBetweenCharacterForwardAndDesDir.ToString());
		GUILayout.Label(m_IsHipHit.ToString());
		GUILayout.Label(m_HipToDesPosDirXZ.ToString());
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
		discreteActions[2] = (base.mainController.inputData.run ? 1 : 0);
		discreteActions[3] = (base.mainController.inputData.grab ? 1 : 0);
		discreteActions[4] = (base.mainController.inputData.jump ? 1 : 0);
	}

	public override void CollectObservations(VectorSensor sensor)
	{
		sensor.AddObservation(closeToPosUtil.currentNormalizedDir);
		sensor.AddObservation(m_AngleBetweenCharacterForwardAndDesDir > 0f);
		sensor.AddObservation(m_IsHipHit);
		sensor.AddObservation(m_IsHeadHit);
	}
}
