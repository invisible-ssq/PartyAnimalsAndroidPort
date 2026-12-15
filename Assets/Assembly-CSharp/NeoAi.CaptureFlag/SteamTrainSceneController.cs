using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class SteamTrainSceneController : CfSceneController
{
	protected GameObject m_RtsRoot1 = null;

	protected GameObject m_RtsRoot2 = null;

	protected Vector3 m_Offset1 = Vector3.zero;

	protected Vector3 m_Offset2 = Vector3.zero;

	protected override void Start()
	{
		base.Start();
		m_CooperationStrategys = new List<ICooperationStrategy>
		{
			new SteamTrainTeamConfigStrategy()
		};
	}

	protected override void RefreshScene()
	{
		base.RefreshScene();
		m_RtsRoot1 = GameObject.Find("Train_Team_01");
		m_RtsRoot2 = GameObject.Find("Train_Team_02");
	}

	protected override void UpdateNavMeshTags()
	{
		m_SceneNavTagObjs.Clear();
		NavMeshTag[] array = new NavMeshTag[4]
		{
			NavMeshTag.DeadZone,
			NavMeshTag.Corner,
			NavMeshTag.RedJumpZone,
			NavMeshTag.BlueJumpZone
		};
		NavMeshTag[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			NavMeshTag key = array2[i];
			GameObject[] array3 = GameObject.FindGameObjectsWithTag(key.ToString());
			if (array3 != null && array3.Length != 0)
			{
				ZoneInfo[] array4 = new ZoneInfo[array3.Length];
				for (int j = 0; j < array3.Length; j++)
				{
					ZoneInfo zoneInfo = new ZoneInfo
					{
						go = array3[j]
					};
					array4[j] = zoneInfo;
				}
				m_SceneNavTagObjs.Add(key, array4);
			}
			else
			{
				m_SceneNavTagObjs.Add(key, new ZoneInfo[0]);
			}
		}
		m_sntObjsDirty = false;
	}

	public Vector3 NavPathPos(Vector3 worldPos)
	{
		GameObject gameObject = null;
		if (worldPos.z > 1f && worldPos.z < 7f)
		{
			gameObject = m_RtsRoot1;
		}
		else if (worldPos.z < -1f && worldPos.z > -7f)
		{
			gameObject = m_RtsRoot2;
		}
		if (gameObject == null)
		{
			return worldPos;
		}
		return worldPos - new Vector3(gameObject.transform.position.x, 0f, 0f);
	}

	public Vector3 WorldPos(Vector3 localPos)
	{
		GameObject gameObject = null;
		if (localPos.z > 1f && localPos.z < 7f)
		{
			gameObject = m_RtsRoot1;
		}
		else if (localPos.z < -1f && localPos.z > -7f)
		{
			gameObject = m_RtsRoot2;
		}
		if (gameObject == null)
		{
			return localPos;
		}
		return localPos + new Vector3(gameObject.transform.position.x, 0f, 0f);
	}

	public override float GetSceneHeight(Vector3 point)
	{
		Vector3 vector = NavPathPos(point);
		float y = m_Desc.HeightField.Height(point);
		vector = new Vector3(vector.x, y, vector.z);
		return WorldPos(vector).y;
	}

	public override bool IsPathPossible(Vector3 worldPos, ref TriangleMeshNode node)
	{
		return PathUtilities.IsNeoPathPossible(NavPathPos(worldPos), ref node);
	}

	protected override void Update()
	{
		base.Update();
		if (base.RedBaseCamp != null && base.BlueBaseCamp != null)
		{
			if (m_Offset1 == Vector3.zero)
			{
				m_Offset1 = base.RedBaseCamp.transform.position - m_RtsRoot1.transform.position;
			}
			if (m_Offset2 == Vector3.zero)
			{
				m_Offset2 = base.BlueBaseCamp.transform.position - m_RtsRoot2.transform.position;
			}
			base.RedBaseCamp.transform.position = m_RtsRoot1.transform.position + m_Offset1;
			base.BlueBaseCamp.transform.position = m_RtsRoot2.transform.position + m_Offset2;
		}
	}

	private void MoveToRoot(GameObject[] goSet, GameObject root)
	{
		if (root != null && goSet.Length != 0)
		{
			GameObject gameObject = goSet[0].transform.parent.gameObject;
			if (gameObject != null)
			{
				gameObject.transform.position = root.transform.position;
			}
		}
	}

	public override ICfTreasureContext GetNearestTreasure(ICfPlayerContext checker, bool checkValid = false, ICfTreasureContext exclude = null)
	{
		float num = float.MaxValue;
		ICfTreasureContext result = null;
		for (int i = 0; i < m_Treasures.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_Treasures[i];
			if (cfTreasureContext != null && exclude != null && cfTreasureContext.GetRootBag() == exclude.GetRootBag())
			{
				continue;
			}
			bool flag = checker.GetMyCampContext().GetZoneAdministorContext().GetZone() == Zone.BaseCampRed;
			if ((!flag && cfTreasureContext.GetPosition().z > 1f && cfTreasureContext.GetPosition().z < 7f) || (flag && cfTreasureContext.GetPosition().z < -1f && cfTreasureContext.GetPosition().z > -7f))
			{
				continue;
			}
			float sqrMagnitude = (cfTreasureContext.GetPosition() - checker.GetMyCampContext().GetZoneAdministorContext().GetPosition()).sqrMagnitude;
			if (!(sqrMagnitude < num))
			{
				continue;
			}
			if (checkValid)
			{
				if (cfTreasureContext.IsGrabbed())
				{
					continue;
				}
				bool flag2 = checker.GetMyCampContext().GetZoneAdministorContext().IsTreasureHolding(cfTreasureContext);
				Zone[] myTransportingZones = checker.GetMyTransportingZones();
				Zone[] array = myTransportingZones;
				foreach (Zone zone in array)
				{
					bool inside = false;
					float dis = 0f;
					GetBoundBoxResults(zone, cfTreasureContext.GetPosition(), ref inside, ref dis);
					flag2 = flag2 || inside;
				}
				if (flag2)
				{
					continue;
				}
			}
			result = cfTreasureContext;
			num = sqrMagnitude;
		}
		return result;
	}
}
