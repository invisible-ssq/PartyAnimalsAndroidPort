using System;
using System.Collections.Generic;
using Character;
using NeoAi;
using UnityEngine;

namespace Pathfinding;

public class NeoPath : AIPath
{
	protected interface MapStrategy
	{
		Vector3 GetFeetPosition();

		Vector3 GetDestination(Vector3 originDst);

		Vector3 GetNextFramePos(Vector3 originNextFramePos);

		Vector3 LocalToWorld(Vector3 origin);
	}

	public class Default_Strategy : MapStrategy
	{
		private NeoPath m_Path = null;

		public Default_Strategy(NeoPath path)
		{
			m_Path = path;
		}

		public virtual Vector3 GetFeetPosition()
		{
			if (m_Path.physicCharacterController == null)
			{
				return m_Path.transform.position;
			}
			Vector3 position = m_Path.characterMainController.rigidbodyLegL2Transform.position;
			Vector3 position2 = m_Path.characterMainController.rigidbodyLegR2Transform.position;
			return position2 + (position - position2) * 0.5f;
		}

		public virtual Vector3 GetDestination(Vector3 originDst)
		{
			return originDst;
		}

		public virtual Vector3 GetNextFramePos(Vector3 originNextFramePos)
		{
			return originNextFramePos;
		}

		public virtual Vector3 LocalToWorld(Vector3 origin)
		{
			return origin;
		}
	}

	private class TransRotateScale_Strategy : Default_Strategy
	{
		protected TransRotateScale_Strategy(NeoPath path)
			: base(path)
		{
		}

		public override Vector3 GetFeetPosition()
		{
			Vector3 feetPosition = base.GetFeetPosition();
			Transform root = GetRoot(feetPosition);
			if (root == null)
			{
				return feetPosition;
			}
			return Matrix4x4.Rotate(root.rotation).inverse * Matrix4x4.Translate(root.position * -1f) * new Vector4(feetPosition.x, feetPosition.y, feetPosition.z, 1f);
		}

		public override Vector3 GetDestination(Vector3 originDst)
		{
			Vector3 vector = originDst;
			Transform root = GetRoot(vector);
			if (root == null)
			{
				return vector;
			}
			return Matrix4x4.Rotate(root.rotation).inverse * Matrix4x4.Translate(root.position * -1f) * new Vector4(vector.x, vector.y, vector.z, 1f);
		}

		public override Vector3 GetNextFramePos(Vector3 originNextFramePos)
		{
			Vector3 vector = originNextFramePos;
			Transform root = GetRoot(vector);
			if (root == null)
			{
				return vector;
			}
			return Matrix4x4.Translate(root.position) * Matrix4x4.Rotate(root.rotation) * new Vector4(vector.x, vector.y, vector.z, 1f);
		}

		protected virtual Transform GetRoot(Vector3 pos)
		{
			return null;
		}
	}

	private class XYB35_Strategy : TransRotateScale_Strategy
	{
		private Transform m_RtsRoot;

		public XYB35_Strategy(NeoPath path)
			: base(path)
		{
			GameObject gameObject = GameObject.Find("Northrop_YB35_Body");
			if (gameObject != null)
			{
				m_RtsRoot = gameObject.transform;
			}
		}

		protected override Transform GetRoot(Vector3 pos)
		{
			return m_RtsRoot;
		}
	}

	private class SteamTrain_Strategy : Default_Strategy
	{
		private Transform m_RtsRoot1;

		private Transform m_RtsRoot2;

		public SteamTrain_Strategy(NeoPath path)
			: base(path)
		{
			GameObject gameObject = GameObject.Find("Train_Team_01");
			if (gameObject != null)
			{
				m_RtsRoot1 = gameObject.transform;
			}
			gameObject = GameObject.Find("Train_Team_02");
			if (gameObject != null)
			{
				m_RtsRoot2 = gameObject.transform;
			}
		}

		private Transform GetRoot(Vector3 pos)
		{
			if (pos.z > 1f && pos.z < 7f)
			{
				return m_RtsRoot1;
			}
			if (pos.z < -1f && pos.z > -7f)
			{
				return m_RtsRoot2;
			}
			return null;
		}

		public override Vector3 GetFeetPosition()
		{
			Vector3 feetPosition = base.GetFeetPosition();
			Transform root = GetRoot(feetPosition);
			if (root == null)
			{
				return feetPosition;
			}
			return feetPosition - new Vector3(root.position.x, 0f, 0f);
		}

		public override Vector3 GetDestination(Vector3 originDst)
		{
			Transform root = GetRoot(originDst);
			if (root == null)
			{
				return originDst;
			}
			return originDst - new Vector3(root.position.x, 0f, 0f);
		}

		public override Vector3 GetNextFramePos(Vector3 originNextFramePos)
		{
			Transform root = GetRoot(originNextFramePos);
			if (root == null)
			{
				return originNextFramePos;
			}
			return originNextFramePos + new Vector3(root.position.x, 0f, 0f);
		}
	}

	public Action<bool, bool, Vector3> onNextFramePositionCalculated = null;

	private PlayerAgent m_Agent;

	private int m_CurrentFrameCount = -1;

	private int m_CalPositionFrameCount = -1;

	private Vector3 m_CurrentCachePosition;

	private Vector3 m_Destination = Vector3.zero;

	protected MapStrategy m_mapStrategy = null;

	private Vector3 m_NextFramePosition = Vector3.zero;

	private static readonly Dictionary<Map, Type> s_NeoPathStrategys = new Dictionary<Map, Type>();

	private PhysicCharacterController physicCharacterController => (Agent == null) ? null : m_Agent.physicCharacterController;

	private MainController characterMainController => m_Agent.MainController;

	private PlayerAgent Agent
	{
		get
		{
			if (m_Agent == null)
			{
				m_Agent = GetComponent<PlayerAgent>();
			}
			return m_Agent;
		}
	}

	public Vector3 Toward
	{
		get
		{
			Vector3 vector = physicCharacterController.GreenHip.transform.rotation * Quaternion.Euler(90f, 0f, 0f) * Vector3.forward;
			return (physicCharacterController != null) ? vector.normalized : Vector3.zero;
		}
	}

	public override Vector3 position => updatePosition ? GetFeetPosition() : simulatedPosition;

	public override Vector3 destination
	{
		get
		{
			return m_mapStrategy.GetDestination(m_Destination);
		}
		set
		{
			m_Destination = value;
		}
	}

	protected override void Awake()
	{
		m_mapStrategy = new Default_Strategy(this);
	}

	protected override void Update()
	{
		if (shouldRecalculatePath)
		{
			SearchPath();
		}
	}

	protected override void FixedUpdate()
	{
		m_CurrentFrameCount++;
		if (canMove)
		{
			Vector3 feetPosition = GetFeetPosition();
			if (Vector3.Distance(feetPosition, destination) > 0.5f)
			{
				MovementUpdate(Time.fixedDeltaTime, out var nextPosition, out var nextRotation);
				FinalizeMovement(nextPosition, nextRotation);
			}
		}
	}

	public override Vector3 GetFeetPosition()
	{
		if (m_mapStrategy == null)
		{
			throw new Exception("mapStrategy null ref");
		}
		if (m_CalPositionFrameCount != m_CurrentFrameCount)
		{
			m_CurrentCachePosition = m_mapStrategy.GetFeetPosition();
			m_CalPositionFrameCount = m_CurrentFrameCount;
		}
		return m_CurrentCachePosition;
	}

	protected override void MovementUpdateInternal(float deltaTime, out Vector3 nextPosition, out Quaternion nextRotation)
	{
		if (updatePosition)
		{
			simulatedPosition = GetFeetPosition();
		}
		Vector3 circleCenter3D = simulatedPosition;
		interpolator.MoveToCircleIntersection2D(circleCenter3D, pickNextWaypointDist, movementPlane);
		nextPosition = base.steeringTarget;
		nextRotation = Quaternion.identity;
	}

	protected override void OnNextFrameRotationCalculated(Quaternion nextRotation)
	{
	}

	public override void FinalizeMovement(Vector3 nextPosition, Quaternion nextRotation)
	{
		OnNextFramePositionCalculated(positionDirty1: false, positionDirty2: false, nextPosition);
	}

	protected override void OnNextFramePositionCalculated(bool positionDirty1, bool positionDirty2, Vector3 nextFramePosition)
	{
		Vector3 normalized = (nextFramePosition - GetFeetPosition()).normalized;
		Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
		m_NextFramePosition = GetFeetPosition() + normalized2 * 2f;
		onNextFramePositionCalculated?.Invoke(positionDirty1, positionDirty2, m_mapStrategy.GetNextFramePos(m_NextFramePosition));
	}

	protected override void OnPathComplete(Path newPath)
	{
		base.OnPathComplete(newPath);
	}

	public bool IsTargetReachable()
	{
		if (path == null)
		{
			return false;
		}
		ABPath aBPath = path as ABPath;
		return (aBPath.endPoint - aBPath.originalEndPoint).sqrMagnitude < 1f;
	}

	private static MapStrategy CreateNeoMapStrategy(Map map, NeoPath path)
	{
		lock (s_NeoPathStrategys)
		{
			if (s_NeoPathStrategys.Count == 0)
			{
				s_NeoPathStrategys.Add(Map.Ichiban, typeof(Default_Strategy));
				s_NeoPathStrategys.Add(Map.Subway, typeof(Default_Strategy));
				s_NeoPathStrategys.Add(Map.RedOctober, typeof(Default_Strategy));
				s_NeoPathStrategys.Add(Map.XYB35, typeof(XYB35_Strategy));
				s_NeoPathStrategys.Add(Map.SteamTrain, typeof(SteamTrain_Strategy));
			}
		}
		if (s_NeoPathStrategys.ContainsKey(map))
		{
			return (MapStrategy)Activator.CreateInstance(s_NeoPathStrategys[map], new object[1] { path });
		}
		return new Default_Strategy(path);
	}

	public void CreateNeoMapStrategy(Map map)
	{
		m_mapStrategy = CreateNeoMapStrategy(map, this);
	}

	public void ClearNeoMapStrategy()
	{
		m_mapStrategy = new Default_Strategy(this);
	}

	public bool IsClimbNodeContained(out PointNode firstClimbNode)
	{
		firstClimbNode = null;
		if (path == null)
		{
			return false;
		}
		for (int i = 0; i < path.path.Count; i++)
		{
			GraphNode graphNode = path.path[i];
			if (graphNode is PointNode { Tag: 6u } pointNode)
			{
				firstClimbNode = pointNode;
				return true;
			}
		}
		return false;
	}
}
