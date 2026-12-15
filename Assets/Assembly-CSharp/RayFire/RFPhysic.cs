using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFPhysic
{
	[Header("Material")]
	public MaterialType materialType = MaterialType.Concrete;

	public PhysicMaterial material;

	[Header("Activation")]
	public bool byActivator = false;

	public bool byCollision = false;

	public bool byImpact = false;

	[Min(0f)]
	public float byVelocity = 0f;

	[Min(0f)]
	public float byOffset = 0f;

	private float Density
	{
		get
		{
			if (materialType == MaterialType.HeavyMetal)
			{
				return 11f;
			}
			if (materialType == MaterialType.LightMetal)
			{
				return 8f;
			}
			if (materialType == MaterialType.DenseRock)
			{
				return 4f;
			}
			if (materialType == MaterialType.PorousRock)
			{
				return 2.5f;
			}
			if (materialType == MaterialType.Concrete)
			{
				return 3f;
			}
			if (materialType == MaterialType.Brick)
			{
				return 2.3f;
			}
			if (materialType == MaterialType.Glass)
			{
				return 1.8f;
			}
			if (materialType == MaterialType.Rubber)
			{
				return 1.4f;
			}
			if (materialType == MaterialType.Ice)
			{
				return 1f;
			}
			if (materialType == MaterialType.Wood)
			{
				return 0.7f;
			}
			return 2f;
		}
	}

	public int MaterialSolidity
	{
		get
		{
			int result = 1;
			if (materialType == MaterialType.HeavyMetal)
			{
				result = 80;
			}
			else if (materialType == MaterialType.LightMetal)
			{
				result = 50;
			}
			else if (materialType == MaterialType.DenseRock)
			{
				result = 22;
			}
			else if (materialType == MaterialType.PorousRock)
			{
				result = 12;
			}
			else if (materialType == MaterialType.Concrete)
			{
				result = 18;
			}
			else if (materialType == MaterialType.Brick)
			{
				result = 10;
			}
			else if (materialType == MaterialType.Glass)
			{
				result = 3;
			}
			else if (materialType == MaterialType.Rubber)
			{
				result = 100;
			}
			else if (materialType == MaterialType.Ice)
			{
				result = 2;
			}
			else if (materialType == MaterialType.Wood)
			{
				result = 4;
			}
			return result;
		}
	}

	public PhysicMaterial PhysMaterial
	{
		get
		{
			if (material != null)
			{
				return material;
			}
			PhysicMaterial physicMaterial = new PhysicMaterial();
			if (materialType == MaterialType.HeavyMetal)
			{
				physicMaterial.name = "HeavyMetal";
				physicMaterial.dynamicFriction = 0.75f;
				physicMaterial.staticFriction = 0.8f;
				physicMaterial.bounciness = 0.17f;
			}
			else if (materialType == MaterialType.LightMetal)
			{
				physicMaterial.name = "LightMetal";
				physicMaterial.dynamicFriction = 0.71f;
				physicMaterial.staticFriction = 0.75f;
				physicMaterial.bounciness = 0.18f;
			}
			else if (materialType == MaterialType.DenseRock)
			{
				physicMaterial.name = "DenseRock";
				physicMaterial.dynamicFriction = 0.82f;
				physicMaterial.staticFriction = 0.87f;
				physicMaterial.bounciness = 0.14f;
			}
			else if (materialType == MaterialType.PorousRock)
			{
				physicMaterial.name = "PorousRock";
				physicMaterial.dynamicFriction = 0.79f;
				physicMaterial.staticFriction = 0.82f;
				physicMaterial.bounciness = 0.16f;
			}
			else if (materialType == MaterialType.Concrete)
			{
				physicMaterial.name = "Concrete";
				physicMaterial.dynamicFriction = 0.81f;
				physicMaterial.staticFriction = 0.83f;
				physicMaterial.bounciness = 0.15f;
			}
			else if (materialType == MaterialType.Brick)
			{
				physicMaterial.name = "Brick";
				physicMaterial.dynamicFriction = 0.66f;
				physicMaterial.staticFriction = 0.7f;
				physicMaterial.bounciness = 0.13f;
			}
			else if (materialType == MaterialType.Glass)
			{
				physicMaterial.name = "Glass";
				physicMaterial.dynamicFriction = 0.43f;
				physicMaterial.staticFriction = 0.43f;
				physicMaterial.bounciness = 0.2f;
			}
			else if (materialType == MaterialType.Rubber)
			{
				physicMaterial.name = "Rubber";
				physicMaterial.dynamicFriction = 0.55f;
				physicMaterial.staticFriction = 0.88f;
				physicMaterial.bounciness = 0.83f;
			}
			else if (materialType == MaterialType.Ice)
			{
				physicMaterial.name = "Ice";
				physicMaterial.dynamicFriction = 0.11f;
				physicMaterial.staticFriction = 0.11f;
				physicMaterial.bounciness = 0f;
			}
			else if (materialType == MaterialType.Wood)
			{
				physicMaterial.name = "Wood";
				physicMaterial.dynamicFriction = 0.6f;
				physicMaterial.staticFriction = 0.7f;
				physicMaterial.bounciness = 0.22f;
			}
			physicMaterial.frictionCombine = PhysicMaterialCombine.Maximum;
			physicMaterial.bounceCombine = PhysicMaterialCombine.Average;
			return physicMaterial;
		}
	}

	public RFPhysic()
	{
		materialType = MaterialType.Concrete;
		material = null;
		byCollision = false;
		byActivator = false;
		byImpact = false;
		byVelocity = 0f;
		byOffset = 0f;
	}

	public void CopyFrom(RFPhysic physics)
	{
		materialType = physics.materialType;
		material = physics.material;
		byCollision = physics.byCollision;
		byActivator = physics.byActivator;
		byImpact = physics.byImpact;
		byVelocity = physics.byVelocity;
		byOffset = physics.byOffset;
	}

	public void TurnOff()
	{
		byCollision = false;
		byActivator = false;
		byImpact = false;
		byVelocity = 0f;
		byOffset = 0f;
	}

	public void SetSimulationType(RayfireRigid scr)
	{
		if (scr.simulationType == SimType.Dynamic)
		{
			SetDynamic(scr.rigidBody);
		}
		else if (scr.simulationType == SimType.Sleeping)
		{
			SetSleeping(scr.rigidBody);
		}
		else if (scr.simulationType == SimType.Inactive)
		{
			SetInactive(scr.rigidBody);
		}
		else if (scr.simulationType == SimType.Kinematic)
		{
			SetKinematic(scr.rigidBody);
		}
		else if (scr.simulationType == SimType.Static)
		{
			SetStatic(scr.rigidBody);
		}
	}

	public void SetDensity(Rigidbody rigidBody)
	{
		if (!rigidBody.isKinematic)
		{
			rigidBody.SetDensity(Density);
		}
	}

	private void SetDynamic(Rigidbody rigidBody)
	{
		rigidBody.isKinematic = false;
		rigidBody.useGravity = true;
		TurnOff();
	}

	private void SetSleeping(Rigidbody rigidBody)
	{
		rigidBody.isKinematic = false;
		rigidBody.useGravity = true;
		TurnOff();
		rigidBody.Sleep();
	}

	private void SetInactive(Rigidbody rigidBody)
	{
		rigidBody.isKinematic = false;
		rigidBody.useGravity = false;
		rigidBody.Sleep();
	}

	private void SetKinematic(Rigidbody rigidBody)
	{
		rigidBody.isKinematic = true;
		rigidBody.useGravity = false;
	}

	private void SetStatic(Rigidbody rigidBody)
	{
		rigidBody.isKinematic = true;
		rigidBody.useGravity = false;
		rigidBody.mass = 0f;
		TurnOff();
	}

	public void SetObjectType(RayfireRigid rigid)
	{
		if (rigid.objectType == ObjectType.NestedCluster || rigid.objectType == ObjectType.ConnectedCluster)
		{
			if (rigid.transForm.childCount == 0)
			{
				if (rigid.meshFilter != null)
				{
					rigid.objectType = ObjectType.Mesh;
					Debug.Log(rigid.gameObject.name + " has no children and can't be simulated as cluster, object will be simulated as fragment", rigid.gameObject);
				}
				if (rigid.meshFilter == null)
				{
					rigid.objectType = ObjectType.Excluded;
					Debug.Log(rigid.gameObject.name + " has no children and can't be simulated as cluster, but also it has no mesh and can't be simulated as fragment as well. Object excluded from simulation.", rigid.gameObject);
				}
			}
		}
		else if (rigid.objectType == ObjectType.Mesh && rigid.meshFilter == null)
		{
			if (rigid.transForm.childCount > 0)
			{
				rigid.objectType = ObjectType.NestedCluster;
				Debug.Log(rigid.gameObject.name + " has no mesh and can't be simulated as fragment, object will be simulated as cluster", rigid.gameObject);
			}
			if (rigid.transForm.childCount == 0)
			{
				rigid.objectType = ObjectType.Excluded;
				Debug.Log(rigid.gameObject.name + " has no mesh and can't be simulated as fragment, but also it has no children and can't be simulated as cluster as well. Object excluded from simulation.", rigid.gameObject);
			}
		}
	}
}
