using System.Collections.Generic;
using UnityEngine;

public class MissileThrustForceUpdater : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public HashSet<MissileThrustForce> MissileThrustForces = new HashSet<MissileThrustForce>();

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		foreach (MissileThrustForce missileThrustForce in MissileThrustForces)
		{
			if (missileThrustForce != null)
			{
				missileThrustForce.CustomUpdate();
			}
		}
	}
}
