using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class Rush : UtilityMovement
{
	public readonly float r_DirectionGapTotal = 0.1f;

	public readonly float r_CalculateDirGapTotal = 2f;

	protected Vector3 m_Direction = Vector3.zero;

	protected TriangleMeshNode m_RushingNode = null;

	protected bool m_CalculateNextGap = false;

	public readonly float r_scaleIntoCorner = 1f;

	public readonly float r_scaleAcDuration = 20f;

	public override BehaviorType Behavior => BehaviorType.Rush;

	public override void OnAwake()
	{
		RegisterCounter(HandleCounter_Direction, r_DirectionGapTotal, Counter.CountDown.UpdateTime);
		base.curPlayerContext.AddAction(HandleCounter_NextFrameGap, r_CalculateDirGapTotal);
		base.OnAwake();
	}

	public override TaskStatus OnUpdate()
	{
		base.curPlayerCtrl.Target(base.curPlayerContext.GetPosition() + m_Direction * 2f);
		return base.OnUpdate();
	}

	protected void HandleCounter_NextFrameGap()
	{
		m_CalculateNextGap = true;
	}

	protected virtual void HandleCounter_Direction()
	{
		TriangleMeshNode sceneMeshNode = base.curSceneContext.GetSceneMeshNode(base.curPlayerContext.GetPosition());
		bool flag = m_RushingNode == null || !m_RushingNode.Equals(sceneMeshNode);
		if (m_CalculateNextGap || flag)
		{
			m_Direction = Direction(base.curSceneContext, base.curPlayerContext, sceneMeshNode, m_RushingNode);
			m_CalculateNextGap = false;
			m_RushingNode = sceneMeshNode;
		}
	}

	protected override float Utility()
	{
		return UtilityFormula(moveIntoCornerLevel.Value, r_scaleIntoCorner, Uti_DeactiveDuration(BehaviorType.Rush, DurationUti.GapRuning), Uti_ActiveDuration(BehaviorType.Rush), r_scaleAcDuration);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
		if (moveIntoCornerLevel != null && moveIntoCornerLevel.Value > 0)
		{
			moveIntoCornerLevel.Value /= 2;
		}
	}

	public static float UtilityFormula(float intoCornerCount, float scaleIntoCorner, float normalizedDeDur, float normalizedDur, float scaleActiveDur)
	{
		return normalizedDeDur * scaleIntoCorner * Mathf.Max(intoCornerCount - 3f, 0f) + scaleActiveDur * normalizedDur;
	}

	public static Vector3 Direction(ISceneContext sceneContext, IPlayerContext playerContext, TriangleMeshNode curNode = null, TriangleMeshNode preNode = null)
	{
		TriangleMeshNode triangleMeshNode = ((curNode == null) ? sceneContext.GetSceneMeshNode(playerContext.GetPosition()) : curNode);
		if (triangleMeshNode == null)
		{
			return Vector3.zero;
		}
		triangleMeshNode.GetVertices(out var v, out var v2, out var v3);
		Vector3[] array = new Vector3[3]
		{
			Vector3.zero,
			Vector3.zero,
			Vector3.zero
		};
		Vector3[] array2 = new Vector3[3]
		{
			(Vector3)v,
			(Vector3)v2,
			(Vector3)v3
		};
		array[0] = (Vector3)v - playerContext.GetPosition();
		array[1] = (Vector3)v2 - playerContext.GetPosition();
		array[2] = (Vector3)v3 - playerContext.GetPosition();
		if (preNode != null && !preNode.Equals(triangleMeshNode))
		{
			float num = 10000f;
			int num2 = -1;
			for (int i = 0; i < array.Length; i++)
			{
				if (num > Vector3.Magnitude(array[i]))
				{
					num = Vector3.Magnitude(array[i]);
					num2 = i;
				}
			}
			array2[num2] = array2[(num2 + 1) % 3];
		}
		if (preNode != null && preNode.Equals(triangleMeshNode))
		{
			float[] array3 = new float[3];
			for (int j = 0; j < Mathf.Min(triangleMeshNode.connections.Length, 4); j++)
			{
				if (!(triangleMeshNode.connections[j].node is TriangleMeshNode triangleMeshNode2))
				{
					continue;
				}
				triangleMeshNode2.GetVertices(out var v4, out var v5, out var v6);
				Vector3 vector = (Vector3)v4;
				Vector3 vector2 = (Vector3)v5;
				Vector3 vector3 = (Vector3)v6;
				for (int k = 0; k < 3; k++)
				{
					Vector3 vector4 = array2[k];
					if ((vector4 - vector).magnitude < 0.1f)
					{
						array3[k] += 1f;
						break;
					}
					if ((vector4 - vector2).magnitude < 0.1f)
					{
						array3[k] += 1f;
						break;
					}
					if ((vector4 - vector3).magnitude < 0.1f)
					{
						array3[k] += 1f;
						break;
					}
				}
			}
			int num3 = 0;
			float num4 = 10000f;
			for (int l = 0; l < array3.Length; l++)
			{
				if (num4 > array3[l])
				{
					num4 = array3[l];
					num3 = l;
				}
			}
			array2[num3] = array2[(num3 + 1) % 3];
		}
		IPlayerContext nearestEnemy = sceneContext.GetNearestEnemy(new AgentId(playerContext.GetId()));
		float num5 = -10000f;
		int num6 = -1;
		for (int m = 0; m < array2.Length; m++)
		{
			float magnitude = (array2[m] - nearestEnemy.GetPosition()).magnitude;
			if (num5 < magnitude)
			{
				num5 = magnitude;
				num6 = m;
			}
		}
		Vector3 zero = Vector3.zero;
		return (array2[num6] - playerContext.GetPosition()).normalized;
	}
}
