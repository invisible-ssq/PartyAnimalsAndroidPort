using RayFire;
using UnityEngine;

public class ActivationEventScript : MonoBehaviour
{
	public bool globalSubscription = false;

	public bool localSubscription = false;

	public RayfireRigid localRigidComponent;

	private void OnEnable()
	{
		if (globalSubscription)
		{
			RFActivationEvent.GlobalEvent += GlobalMethod;
		}
		if (localSubscription && localRigidComponent != null)
		{
			localRigidComponent.activationEvent.LocalEvent += LocalMethod;
		}
	}

	private void OnDisable()
	{
		if (globalSubscription)
		{
			RFActivationEvent.GlobalEvent -= GlobalMethod;
		}
		if (localSubscription && localRigidComponent != null)
		{
			localRigidComponent.activationEvent.LocalEvent -= LocalMethod;
		}
	}

	private void LocalMethod(RayfireRigid rigid)
	{
		Debug.Log("Local activation: " + rigid.name + " was just activated");
	}

	private void GlobalMethod(RayfireRigid rigid)
	{
		Debug.Log("Global activation: " + rigid.name + " was just activated");
	}
}
