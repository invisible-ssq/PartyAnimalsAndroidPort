using System.Collections.Generic;
using Bolt;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.SlowMotion;
using UnityEngine;

namespace Recreate.Scripts.Network.Helpers;

[DisallowMultipleComponent]
public class TransNetworkHelper : BaseNetworkHelper
{
	public interface ILocationCallback
	{
		void OnNewLocation(Vector3 position, Quaternion rotation);
	}

	public bool syncLocalTransform;

	public bool isHighPrecision;

	private bool m_IsStopSync;

	private Rigidbody m_Rigidbody;

	private bool m_HasRigidbody;

	private SlowMotionHelper m_SlowMotionHelper;

	private HashSet<ILocationCallback> m_Callbacks = new HashSet<ILocationCallback>();

	private Transform m_Self;

	private Transform m_Parent;

	public bool isStopSync
	{
		get
		{
			return m_IsStopSync;
		}
		set
		{
			if (m_IsStopSync == value)
			{
				return;
			}
			m_IsStopSync = value;
			if (base.entity != null)
			{
				if (m_IsStopSync)
				{
					base.entity.StopSync();
				}
				else
				{
					base.entity.StartSync();
				}
			}
		}
	}

	protected override PrefabId prefabId
	{
		get
		{
			if (syncLocalTransform)
			{
				return isHighPrecision ? BoltPrefabs.DetachedHpLocalTransNetworkEntity : BoltPrefabs.DetachedLocalTransNetworkEntity;
			}
			return isHighPrecision ? BoltPrefabs.DetachedHpTransNetworkEntity : BoltPrefabs.DetachedTransNetworkEntity;
		}
	}

	public void RegisterCallback(ILocationCallback locationCallback)
	{
		m_Callbacks.Add(locationCallback);
	}

	public void UnregisterCallback(ILocationCallback locationCallback)
	{
		if (m_Callbacks.Contains(locationCallback))
		{
			m_Callbacks.Remove(locationCallback);
		}
	}

	public void SetKinematic(bool isKinematic)
	{
		if (m_Rigidbody != null)
		{
			m_Rigidbody.isKinematic = isKinematic;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay && GetComponent<TransformReplayHelper>() == null)
		{
			base.gameObject.AddComponent<TransformReplayHelper>();
		}
		m_SlowMotionHelper = new SlowMotionHelper(base.name);
		m_Rigidbody = GetComponent<Rigidbody>();
		m_HasRigidbody = m_Rigidbody != null;
		m_Self = base.transform;
		m_Parent = m_Self.parent;
		if (BoltNetwork.isClient)
		{
			SetKinematic(isKinematic: true);
		}
		if (syncLocalTransform && m_Parent == null)
		{
			Debug.LogErrorFormat("[TransNetworkHelper](Awake) parent is null, no need to sync local transform on {0}", base.name);
			syncLocalTransform = false;
		}
	}

	protected override void OnDetachedEntityInstantiate()
	{
		((DetachedTransNetworkEntity)base.entity).helper = this;
	}

	public void SetTransform(Vector3 position, Quaternion rotation)
	{
		m_SlowMotionHelper.MyFixedUpdate(ref position, ref rotation);
		foreach (ILocationCallback callback in m_Callbacks)
		{
			callback.OnNewLocation(position, rotation);
		}
		if (isStopSync)
		{
			return;
		}
		if (m_HasRigidbody)
		{
			if (m_Rigidbody != null)
			{
				if (syncLocalTransform)
				{
					m_Rigidbody.MovePosition(m_Parent.TransformPoint(position));
					m_Rigidbody.MoveRotation(m_Parent.rotation * rotation);
				}
				else
				{
					m_Rigidbody.MovePosition(position);
					m_Rigidbody.MoveRotation(rotation);
				}
			}
		}
		else if (m_Self != null)
		{
			if (syncLocalTransform)
			{
				m_Self.localPosition = position;
				m_Self.localRotation = rotation;
			}
			else
			{
				m_Self.position = position;
				m_Self.rotation = rotation;
			}
		}
	}
}
