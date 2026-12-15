using Pathfinding;
using UnityEngine;

namespace NeoAi;

public class Xyb35SceneController : AiSceneController
{
	protected GameObject m_RtsRoot = null;

	protected override void RefreshScene()
	{
		base.RefreshScene();
		m_RtsRoot = GameObject.Find("Northrop_YB35_Body");
		foreach (SafeZoneHint sceneSafeZone in m_SceneSafeZones)
		{
			sceneSafeZone.actionForPosition = (Vector3 x) => (m_RtsRoot == null) ? x : ((Vector3)(Matrix4x4.Translate(m_RtsRoot.transform.position) * Matrix4x4.Rotate(m_RtsRoot.transform.rotation) * new Vector4(x.x, x.y, x.z, 1f)));
		}
	}

	public Vector3 NavPathPos(Vector3 worldPos)
	{
		return Matrix4x4.Rotate(m_RtsRoot.transform.rotation).inverse * Matrix4x4.Translate(m_RtsRoot.transform.position * -1f) * new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f);
	}

	public Vector3 WorldPos(Vector3 localPos)
	{
		return Matrix4x4.Translate(m_RtsRoot.transform.position) * Matrix4x4.Rotate(m_RtsRoot.transform.rotation) * new Vector4(localPos.x, localPos.y, localPos.z, 1f);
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
		ZoneInfo[] array = m_SceneNavTagObjs[NavMeshTag.DeadZone];
		if (array.Length != 0 && m_RtsRoot != null)
		{
			GameObject gameObject = array[0].go.transform.parent.gameObject;
			if (gameObject != null)
			{
				gameObject.transform.position = m_RtsRoot.transform.position;
				gameObject.transform.rotation = m_RtsRoot.transform.rotation;
			}
		}
	}
}
