using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenEffect;

public class EffectSystem : AutoCreateSingleton<EffectSystem>
{
	private class EffectCollection<T> where T : EffectTargetBase
	{
		public List<T> effects;

		private static EffectCollection<T> _instance;

		private static EffectCollection<T> instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new EffectCollection<T>();
				}
				return _instance;
			}
			set
			{
				_instance = value;
			}
		}

		private EffectCollection()
		{
			effects = new List<T>();
			Debug.Log($"[EffectCollection<{typeof(T)}>] initialized");
		}

		public static void RegisterEffectComponent(T effectComponent)
		{
			if (!instance.effects.Contains(effectComponent))
			{
				instance.effects.Add(effectComponent);
			}
		}

		public static void UnregisterEffectComponent(T effectComponent)
		{
			if (instance.effects.Contains(effectComponent))
			{
				instance.effects.Remove(effectComponent);
			}
			if (instance.effects.Count == 0)
			{
				instance = null;
				Debug.Log($"[EffectCollection<{typeof(T)}>] uninitialized");
			}
		}

		public static bool TryGetEffect(GameObject effectGO, out T effectComponent)
		{
			effectComponent = null;
			for (int i = 0; i < instance.effects.Count; i++)
			{
				if (instance.effects[i] == null)
				{
					instance.effects.RemoveAt(i);
					Debug.LogError("Missing EffectComponent, Please Call[UnregisterEffectComponent] before delete it");
				}
				else if (instance.effects[i].gameObject == effectGO && instance.effects[i] != null)
				{
					effectComponent = instance.effects[i];
					return true;
				}
			}
			return false;
		}
	}

	private List<IRenderTarget> m_RenderTargets;

	public List<IRenderTarget> registedTargets => m_RenderTargets;

	public event Action<IRenderTarget> onTargetAdd = delegate
	{
	};

	public event Action<IRenderTarget> onTargetRemoved = delegate
	{
	};

	public void RegisterEffectComponent<T>(T effectComponent) where T : EffectTargetBase
	{
		EffectCollection<T>.RegisterEffectComponent(effectComponent);
	}

	public void UnregisterEffectComponent<T>(T effectComponent) where T : EffectTargetBase
	{
		EffectCollection<T>.UnregisterEffectComponent(effectComponent);
	}

	public bool TryGetEffect<T>(GameObject effectGO, out T effectComponent) where T : EffectTargetBase
	{
		return EffectCollection<T>.TryGetEffect(effectGO, out effectComponent);
	}

	public bool TryPlayEffect<T>(GameObject effectGO) where T : EffectTargetBase
	{
		T effectComponent = null;
		if (EffectCollection<T>.TryGetEffect(effectGO, out effectComponent))
		{
			effectComponent.Play();
		}
		return false;
	}

	public bool TryStopEffect<T>(GameObject effectGO) where T : StageBasedEffect
	{
		T effectComponent = null;
		if (EffectCollection<T>.TryGetEffect(effectGO, out effectComponent))
		{
			effectComponent.Stop();
		}
		return false;
	}

	public void Add(IRenderTarget target)
	{
		if (m_RenderTargets == null)
		{
			m_RenderTargets = new List<IRenderTarget>();
		}
		if (!m_RenderTargets.Contains(target))
		{
			m_RenderTargets.Add(target);
			try
			{
				this.onTargetAdd(target);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}

	public void Remove(IRenderTarget target)
	{
		if (m_RenderTargets == null || !m_RenderTargets.Contains(target))
		{
			return;
		}
		m_RenderTargets.Remove(target);
		try
		{
			this.onTargetRemoved(target);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
