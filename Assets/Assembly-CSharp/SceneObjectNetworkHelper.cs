using System;
using System.Collections.Generic;
using Bolt;
using Network;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.Network.Helpers;
using Recreate.Scripts.SlowMotion;
using UnityEngine;

[Obsolete("Use TransNetworkHelper instead")]
public class SceneObjectNetworkHelper : BaseNetworkHelper
{
	public interface ILocationCallback
	{
		void OnNewLocation(Vector3 position, Quaternion rotation);
	}

	public List<Transform> movableParts;

	private bool m_IsSyncStopped;

	private readonly Dictionary<Transform, Rigidbody> m_Rigibodies = new Dictionary<Transform, Rigidbody>();

	private readonly List<SlowMotionHelper> m_SlowMotionHelpers = new List<SlowMotionHelper>();

	private HashSet<ILocationCallback> m_Callbacks = new HashSet<ILocationCallback>();

	protected override PrefabId prefabId => BoltPrefabs.DetachedSceneObjectNetworkEntity;

	public bool isShown { get; set; }

	public bool stopSync
	{
		get
		{
			return m_IsSyncStopped;
		}
		set
		{
			if (m_IsSyncStopped != value)
			{
				m_IsSyncStopped = value;
			}
		}
	}

	private bool m_IsLastFrameShown { get; set; }

	public void RegisterCallback(ILocationCallback locationCallback)
	{
		m_Callbacks.Add(locationCallback);
	}

	public void SetTransform(int i, Vector3 position, Quaternion rotation)
	{
		m_SlowMotionHelpers[i].MyFixedUpdate(ref position, ref rotation);
		foreach (ILocationCallback callback in m_Callbacks)
		{
			callback.OnNewLocation(position, rotation);
		}
		if (!stopSync)
		{
			if (m_Rigibodies.ContainsKey(movableParts[i]))
			{
				m_Rigibodies[movableParts[i]].MovePosition(position);
				m_Rigibodies[movableParts[i]].MoveRotation(rotation);
			}
			else
			{
				movableParts[i].position = position;
				movableParts[i].rotation = rotation;
			}
		}
	}

	public void SetKinematic(bool isKinematic)
	{
		foreach (KeyValuePair<Transform, Rigidbody> rigibody in m_Rigibodies)
		{
			rigibody.Value.isKinematic = isKinematic;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		bool isLastFrameShown = (isShown = true);
		m_IsLastFrameShown = isLastFrameShown;
		if (movableParts.Count == 0)
		{
			movableParts.Add(base.gameObject.transform);
		}
		foreach (Transform movablePart in movableParts)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
			{
				movablePart.gameObject.AddComponent<TransformReplayHelper>();
				movablePart.gameObject.AddComponent<ReplayDestroyable>();
			}
			m_SlowMotionHelpers.Add(new SlowMotionHelper(base.name));
			Rigidbody component = movablePart.GetComponent<Rigidbody>();
			if (component != null)
			{
				m_Rigibodies.Add(movablePart, component);
			}
		}
		DestroyComponent<SceneObjectNetworkEntity>();
	}

	protected override void Start()
	{
		base.Start();
	}

	protected virtual void Update()
	{
		if (m_IsLastFrameShown != isShown)
		{
			EnableOrDisableChildren(isShown);
			m_IsLastFrameShown = isShown;
		}
	}

	protected virtual void EnableOrDisableChildren(bool enable)
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			base.transform.GetChild(i).gameObject.SetActive(enable);
		}
	}

	protected override void OnDetachedEntityInstantiate()
	{
		((DetachedSceneObjectNetworkEntity)base.entity).sceneObjectNetworkHelper = this;
	}

	public DetachedSceneObjectNetworkEntity GetDetachedSceneObjectEntity()
	{
		return (DetachedSceneObjectNetworkEntity)base.entity;
	}
}
