using UnityEngine;

namespace GreenEffect;

public interface IComponent
{
	bool enabled { get; }

	GameObject gameObject { get; }

	Transform transform { get; }

	void OnEnable();

	void OnDisable();
}
