using System.Collections.Generic;
using NeoAi;
using UnityEngine;

public class MlAgentsSceneRoot : SingletonMonoBehaviour<MlAgentsSceneRoot>
{
	private Dictionary<NavMeshTag, ZoneInfo[]> m_SceneNavTagObjs = new Dictionary<NavMeshTag, ZoneInfo[]>(new NavMeshTagComparer());

	public void GetDeadZoneInfo(Vector3 agentPos, ref bool isInDeadZone, ref Vector2 deadZoneDirection)
	{
		isInDeadZone = false;
		deadZoneDirection = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		if (!m_SceneNavTagObjs.ContainsKey(NavMeshTag.DeadZone))
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(NavMeshTag.DeadZone.ToString());
			if (array != null && array.Length != 0)
			{
				ZoneInfo[] array2 = new ZoneInfo[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					ZoneInfo zoneInfo = new ZoneInfo
					{
						go = array[i]
					};
					array2[i] = zoneInfo;
				}
				m_SceneNavTagObjs.Add(NavMeshTag.DeadZone, array2);
			}
			else
			{
				m_SceneNavTagObjs.Add(NavMeshTag.DeadZone, new ZoneInfo[0]);
			}
		}
		ZoneInfo[] array3 = m_SceneNavTagObjs[NavMeshTag.DeadZone];
		for (int j = 0; j < array3.Length; j++)
		{
			GameObject go = array3[j].go;
			if (go != null)
			{
				Transform transform = go.transform;
				Bounds bounds = default(Bounds);
				bounds.center = Vector3.zero;
				bounds.size = transform.lossyScale;
				Bounds bounds2 = bounds;
				Vector3 vector = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one).inverse * new Vector4(agentPos.x, agentPos.y, agentPos.z, 1f);
				isInDeadZone = bounds2.Contains(vector);
				Vector3 vector2 = bounds2.ClosestPoint(vector);
				Vector3 vector3 = vector2 - vector;
				float magnitude = vector3.magnitude;
				if (magnitude < deadZoneDirection.magnitude)
				{
					Vector3 vector4 = ((Vector3)(transform.localToWorldMatrix * new Vector4(vector3.normalized.x, vector3.normalized.y, vector3.normalized.z, 0f)).normalized).normalized * magnitude;
					deadZoneDirection.x = vector4.x;
					deadZoneDirection.y = vector4.z;
				}
			}
		}
	}
}
