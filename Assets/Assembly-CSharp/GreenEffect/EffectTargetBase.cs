using UnityEngine;

namespace GreenEffect;

public abstract class EffectTargetBase : IComponent, IEffectTarget
{
	[SerializeField]
	protected string m_EffectName;

	[SerializeField]
	protected bool m_IsPlaying;

	protected GameObject m_GameObject;

	public virtual string effectName => m_EffectName;

	public virtual bool isPlaying
	{
		get
		{
			return m_IsPlaying;
		}
		set
		{
			m_IsPlaying = value;
		}
	}

	public virtual bool enabled { get; protected set; }

	public GameObject gameObject => m_GameObject;

	public Transform transform => m_GameObject.transform;

	public abstract void Play();

	public virtual void OnEnable()
	{
		enabled = true;
	}

	public virtual void OnDisable()
	{
		enabled = false;
	}

	public static T AddComponent<T>(GameObject target) where T : EffectTargetBase, new()
	{
		return new T
		{
			m_GameObject = target
		};
	}
}
