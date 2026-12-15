using RayFire;
using UnityEngine;

public class DemolitionEventScript : MonoBehaviour
{
	public bool globalSubscription = false;

	public bool localSubscription = false;

	public RayfireRigid localRigidComponent;

	private void OnEnable()
	{
		if (globalSubscription)
		{
			RFDemolitionEvent.GlobalEvent += GlobalMethod;
		}
		if (localSubscription && localRigidComponent != null)
		{
			localRigidComponent.demolitionEvent.LocalEvent += LocalMethod;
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
			localRigidComponent.demolitionEvent.LocalEvent -= LocalMethod;
		}
	}

	private void LocalMethod(RayfireRigid rigid)
	{
		Debug.Log("Local demolition: " + rigid.name + " was just demolished and created " + rigid.fragments.Count + " fragments");
		Debug.Log("Contact point: " + rigid.contactPoint);
		base.transform.position = rigid.contactPoint;
	}

	private void GlobalMethod(RayfireRigid rigid)
	{
		Debug.Log("Global demolition: " + rigid.name + " was just demolished and created " + rigid.fragments.Count + " fragments");
		Debug.Log("Contact point: " + rigid.contactPoint);
		base.transform.position = rigid.contactPoint;
	}
}
