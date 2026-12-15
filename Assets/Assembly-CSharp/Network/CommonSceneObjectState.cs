using System;
using System.Collections.Generic;
using System.Reflection;
using Bolt;
using UnityEngine;

namespace Network;

public class CommonSceneObjectState : ISceneObjectState, IBaseDetachedState, IState, IDisposable
{
	protected IState _state;

	public NetworkTransform SceneObjectTransform0
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).SceneObjectTransform0;
			}
			return ((IHpSceneObjectState)_state).SceneObjectTransform0;
		}
	}

	public NetworkTransform SceneObjectTransform1
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).SceneObjectTransform1;
			}
			return ((IHpSceneObjectState)_state).SceneObjectTransform1;
		}
	}

	public NetworkTransform SceneObjectTransform2
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).SceneObjectTransform2;
			}
			return ((IHpSceneObjectState)_state).SceneObjectTransform2;
		}
	}

	public NetworkTransform SceneObjectTransform3
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).SceneObjectTransform3;
			}
			return ((IHpSceneObjectState)_state).SceneObjectTransform3;
		}
	}

	public NetworkTransform SceneObjectTransform4
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).SceneObjectTransform4;
			}
			return ((IHpSceneObjectState)_state).SceneObjectTransform4;
		}
	}

	public bool IsShown
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).IsShown;
			}
			return ((IHpSceneObjectState)_state).IsShown;
		}
		set
		{
			if (_state is ISceneObjectState)
			{
				((ISceneObjectState)_state).IsShown = value;
			}
			else
			{
				((IHpSceneObjectState)_state).IsShown = value;
			}
		}
	}

	public string bundleName
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).bundleName;
			}
			return ((IHpSceneObjectState)_state).bundleName;
		}
		set
		{
			if (_state is ISceneObjectState)
			{
				((ISceneObjectState)_state).bundleName = value;
			}
			((IHpSceneObjectState)_state).bundleName = value;
		}
	}

	public string assetName
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).assetName;
			}
			return ((IHpSceneObjectState)_state).assetName;
		}
		set
		{
			if (_state is ISceneObjectState)
			{
				((ISceneObjectState)_state).assetName = value;
			}
			((IHpSceneObjectState)_state).assetName = value;
		}
	}

	public string nameInScene
	{
		get
		{
			if (_state is ISceneObjectState)
			{
				return ((ISceneObjectState)_state).nameInScene;
			}
			return ((IHpSceneObjectState)_state).nameInScene;
		}
		set
		{
			if (_state is ISceneObjectState)
			{
				((ISceneObjectState)_state).nameInScene = value;
			}
			((IHpSceneObjectState)_state).nameInScene = value;
		}
	}

	public Animator Animator => _state.Animator;

	public IEnumerable<Animator> AllAnimators => _state.AllAnimators;

	public CommonSceneObjectState(IState state)
	{
		_state = state;
	}

	public void SetTransformsInternal(NetworkTransform transform, Transform simulate)
	{
		try
		{
			Type typeFromHandle = typeof(NetworkTransform);
			Assembly assembly = typeFromHandle.Assembly;
			PropertyInfo property = assembly.GetType("Bolt.NetworkState").GetProperty("Storage", BindingFlags.Instance | BindingFlags.NonPublic);
			object value = property.GetValue(_state, null);
			Type type = assembly.GetType("Bolt.NetworkStorage");
			FieldInfo field = type.GetField("Values", BindingFlags.Instance | BindingFlags.Public);
			Array array = (Array)field.GetValue(value);
			int num = (int)typeFromHandle.GetField("PropertyIndex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(transform);
			object value2 = array.GetValue(num);
			object value3 = array.GetValue(num + 1);
			Type type2 = assembly.GetType("Bolt.NetworkValue");
			Vector3 vector = (Vector3)type2.GetField("Vector3", BindingFlags.Instance | BindingFlags.Public).GetValue(value2);
			Quaternion quaternion = (Quaternion)type2.GetField("Quaternion", BindingFlags.Instance | BindingFlags.Public).GetValue(value3);
			if (vector == Vector3.zero && quaternion == Quaternion.identity)
			{
				SetTransforms(transform, simulate);
				return;
			}
			MethodInfo method = typeof(NetworkTransform).GetMethod("SetTransformsInternal", BindingFlags.Instance | BindingFlags.NonPublic);
			method.Invoke(transform, new object[2] { simulate, null });
		}
		catch (Exception ex)
		{
			Debug.LogError("Scene Objects Set Transforms Error, Use Old Method" + ex);
			SetTransforms(transform, simulate);
		}
	}

	public void Dispose()
	{
		_state.Dispose();
	}

	public void SetAnimator(Animator animator)
	{
		_state.SetAnimator(animator);
	}

	public void AddAnimator(Animator animator)
	{
		_state.AddAnimator(animator);
	}

	public void AddCallback(string path, PropertyCallback callback)
	{
		_state.AddCallback(path, callback);
	}

	public void AddCallback(string path, PropertyCallbackSimple callback)
	{
		_state.AddCallback(path, callback);
	}

	public void RemoveCallback(string path, PropertyCallback callback)
	{
		_state.RemoveCallback(path, callback);
	}

	public void RemoveCallback(string path, PropertyCallbackSimple callback)
	{
		_state.RemoveCallback(path, callback);
	}

	public void RemoveAllCallbacks()
	{
		_state.RemoveAllCallbacks();
	}

	public void SetDynamic(string property, object value)
	{
		_state.SetDynamic(property, value);
	}

	public object GetDynamic(string property)
	{
		return _state.GetDynamic(property);
	}

	public bool TrySetDynamic(string property, object value)
	{
		return _state.TrySetDynamic(property, value);
	}

	public bool TryGetDynamic(string property, out object value)
	{
		return _state.TryGetDynamic(property, out value);
	}

	public void SetTeleport(NetworkTransform transform)
	{
		_state.SetTeleport(transform);
	}

	public void SetTransforms(NetworkTransform transform, Transform simulate)
	{
		_state.SetTransforms(transform, simulate);
	}

	public void SetTransforms(NetworkTransform transform, Transform simulate, Transform render)
	{
		_state.SetTransforms(transform, simulate, render);
	}

	public void ForceTransform(NetworkTransform transform, Vector3 position)
	{
		_state.ForceTransform(transform, position);
	}

	public void ForceTransform(NetworkTransform transform, Vector3 position, Quaternion rotation)
	{
		_state.ForceTransform(transform, position, rotation);
	}
}
