using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[AddComponentMenu("RayFire/Rayfire Gun")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-gun-component/")]
public class RayfireGun : MonoBehaviour
{
	[HideInInspector]
	public bool showRay = true;

	[HideInInspector]
	public bool showHit = true;

	[HideInInspector]
	public bool shooting = false;

	[Header("Properties")]
	public AxisType axis = AxisType.XRed;

	[Range(0f, 100f)]
	public float maxDistance = 50f;

	public Transform target;

	[Header("Burst")]
	[Range(2f, 20f)]
	public int rounds = 1;

	[Range(0.01f, 5f)]
	public float rate = 0.3f;

	[Header("Impact")]
	[Range(0f, 5f)]
	public float strength = 1f;

	[Range(0f, 3f)]
	public float radius = 1f;

	[Header("Damage")]
	[Range(0f, 100f)]
	public float damage = 1f;

	[Header("Impact particles")]
	public bool debris = true;

	public bool dust = true;

	[Header("Decals")]
	[Header("Impact flash")]
	public bool enableImpactFlash = true;

	[Range(0.1f, 5f)]
	public float flashStrength = 0.6f;

	[Range(0.01f, 10f)]
	public float flashRange = 6f;

	[Range(0.01f, 2f)]
	public float flashDistance = 0.4f;

	public Color flashColor = new Color(1f, 1f, 0.8f);

	[Header("Projectile")]
	[Header("Filters")]
	[HideInInspector]
	public int mask = -1;

	[HideInInspector]
	public string tagFilter = "Untagged";

	public RFShotEvent shotEvent = new RFShotEvent();

	public Vector3 ShootVector
	{
		get
		{
			if (target != null)
			{
				return (target.position - base.transform.position).normalized;
			}
			if (axis == AxisType.XRed)
			{
				return base.transform.right;
			}
			if (axis == AxisType.YGreen)
			{
				return base.transform.up;
			}
			if (axis == AxisType.ZBlue)
			{
				return base.transform.forward;
			}
			return base.transform.up;
		}
	}

	public void StartShooting()
	{
		if (!shooting)
		{
			StartCoroutine(StartShootCor());
		}
	}

	private IEnumerator StartShootCor()
	{
		int shootId = 0;
		shooting = true;
		while (shooting)
		{
			Shoot(shootId);
			shootId++;
			yield return new WaitForSeconds(rate);
		}
	}

	public void StopShooting()
	{
		shooting = false;
	}

	public void Shoot(int shootId = 1)
	{
		Vector3 shootVector = ShootVector;
		if (shootId > 1)
		{
			shootVector = ShootVector;
		}
		Vector3 position = base.transform.position;
		Shoot(position, shootVector);
	}

	public void Shoot(Vector3 shootPosition, Vector3 shootVector)
	{
		QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;
		RaycastHit hitInfo;
		bool flag = Physics.Raycast(shootPosition, shootVector, out hitInfo, maxDistance, mask, queryTriggerInteraction);
		Vector3 point = hitInfo.point;
		Vector3 normal = hitInfo.normal;
		if (!flag)
		{
			return;
		}
		Transform transform = hitInfo.transform;
		if (!(tagFilter != "Untagged") || !(base.tag != transform.tag))
		{
			if (enableImpactFlash)
			{
				ImpactFlash(hitInfo.point, hitInfo.normal);
			}
			RayfireRigid component = transform.GetComponent<RayfireRigid>();
			if (!(component == null) && (!component.damage.enable || !component.ApplyDamage(damage, point, radius) || component.fragments == null || component.fragments.Count <= 0 || Physics.Raycast(shootPosition, shootVector, out hitInfo, maxDistance, mask, queryTriggerInteraction)))
			{
				point = hitInfo.point;
				normal = hitInfo.normal;
				component = hitInfo.transform.GetComponent<RayfireRigid>();
				List<RayfireRigid> rigidList = ActivationCheck(component, point, radius);
				ImpactHit(rigidList, point, shootVector, hitInfo.normal);
				ImpactDebris(component, point, normal);
				ImpactDust(component, point, normal);
				shotEvent.InvokeLocalEvent(this);
				RFShotEvent.InvokeGlobalEvent(this);
			}
		}
	}

	public void Burst()
	{
		if (!shooting)
		{
			StartCoroutine(BurstCor());
		}
	}

	private IEnumerator BurstCor()
	{
		shooting = true;
		for (int i = 0; i < rounds; i++)
		{
			if (!shooting)
			{
				break;
			}
			Shoot(i);
			yield return new WaitForSeconds(rate);
		}
	}

	private void ImpactFlash(Vector3 position, Vector3 normal)
	{
		Vector3 position2 = normal * flashDistance + position;
		GameObject gameObject = new GameObject("impactFlash");
		gameObject.transform.position = position2;
		Light light = gameObject.AddComponent<Light>();
		light.color = flashColor;
		light.intensity = flashStrength;
		light.range = flashRange;
		light.shadows = LightShadows.Hard;
		Object.Destroy(gameObject, 0.2f);
	}

	private void ImpactDebris(RayfireRigid scrRigid, Vector3 impactPos, Vector3 impactNormal)
	{
		if (debris && scrRigid.debris.onImpact)
		{
			RFDebris.CreateDebrisImpact(scrRigid, impactPos, impactNormal, 20);
		}
	}

	private void ImpactDust(RayfireRigid scrRigid, Vector3 impactPos, Vector3 impactNormal)
	{
		if (dust && scrRigid.dust.onImpact)
		{
			RFDust.CreateDustImpact(scrRigid, impactPos, impactNormal, 20);
		}
	}

	private List<RayfireRigid> ActivationCheck(RayfireRigid scrTarget, Vector3 position, float radius)
	{
		List<RayfireRigid> list = new List<RayfireRigid> { scrTarget };
		if (radius > 0f)
		{
			Collider[] array = Physics.OverlapSphere(position, radius, mask);
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				if (!(tagFilter != "Untagged") || !(collider.tag != tagFilter))
				{
					RayfireRigid component = collider.gameObject.GetComponent<RayfireRigid>();
					if (component != null && !list.Contains(component))
					{
						list.Add(component);
					}
				}
			}
		}
		foreach (RayfireRigid item in list)
		{
			ActivationCheck(item);
		}
		return list;
	}

	private void ActivationCheck(RayfireRigid scrRigid)
	{
		if ((scrRigid.simulationType == SimType.Inactive || scrRigid.simulationType == SimType.Kinematic) && scrRigid.physics.byImpact)
		{
			scrRigid.Activate();
		}
	}

	private void ImpactHit(List<RayfireRigid> rigidList, Vector3 impactPos, Vector3 shootVector, Vector3 impactNormal)
	{
		if (!(strength > 0f))
		{
			return;
		}
		foreach (RayfireRigid rigid in rigidList)
		{
			if (rigid.rigidBody != null && !rigid.rigidBody.isKinematic)
			{
				Vector3 force = shootVector * strength;
				rigid.rigidBody.AddForceAtPosition(force, impactPos, ForceMode.VelocityChange);
			}
		}
	}
}
