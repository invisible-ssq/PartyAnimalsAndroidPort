using System.Collections.Generic;
using UnityEngine;

public class YB35Frozen : MonoBehaviour
{
	public LayerMask planeColliderLayer;

	public Collider[] planeColliders;

	public Transform frozenCenterA;

	public Transform frozenCenterB;

	public Transform frozenCenterC;

	public Transform frozenCenterD;

	public float[] frozenCenterADistances;

	public float[] frozenCenterBDistances;

	public float[] frozenCenterCDistances;

	public float[] frozenCenterDDistances;

	private int m_frozenCenterIndex = 0;

	private float m_extraWindSpeed = 0f;

	private List<int> indexList = new List<int>();

	public YB35FrozenForSync frozenForSync;

	public YB35PhysicsController yb35PhysicsController;

	public List<Transform> WineColliderTransforms;

	public static float maxRadius = 50.6f;

	private float cachedRadius = maxRadius;

	private float m_radius = maxRadius;

	private float m_normalizedRadius;

	public float gradientRange = 13f;

	public float minFriction = 0f;

	private int fixedUpdateCount = 0;

	public float extraWindSpeed
	{
		get
		{
			return m_extraWindSpeed;
		}
		set
		{
			if (m_extraWindSpeed != value)
			{
				m_extraWindSpeed = value;
				yb35PhysicsController.extraWindSpeed = value;
			}
		}
	}

	private int frozenCenterIndex
	{
		get
		{
			return m_frozenCenterIndex;
		}
		set
		{
			if (m_frozenCenterIndex != value)
			{
				m_frozenCenterIndex = value;
				frozenForSync.centerIndex = value;
			}
		}
	}

	private float radius
	{
		get
		{
			return m_radius;
		}
		set
		{
			if (value != m_radius)
			{
				m_radius = value;
				if (value >= maxRadius)
				{
					ResetAllCollidersFriction();
				}
			}
		}
	}

	public float NormalizedRadius
	{
		get
		{
			return m_normalizedRadius;
		}
		set
		{
			if (m_normalizedRadius != value)
			{
				value = Mathf.Clamp(value, 0f, 1f);
				m_normalizedRadius = value;
				radius = value * maxRadius;
				frozenForSync.radiusInt = Mathf.CeilToInt(value * 255f);
			}
		}
	}

	public void RandomFrozenCenter()
	{
		int num = Random.Range(0, 4);
		if (indexList.Count < 4)
		{
			while (indexList.Contains(num))
			{
				num = Random.Range(0, 4);
			}
		}
		else
		{
			while (num == indexList[3])
			{
				num = Random.Range(0, 4);
			}
			indexList.Clear();
		}
		indexList.Add(num);
		frozenCenterIndex = num;
	}

	public void ForceToSetFrozenCenter(int i)
	{
		frozenCenterIndex = Mathf.Clamp(i, 0, 3);
	}

	private void SetColliderFriction(Collider c, float dynamicF, float staticF, PhysicMaterialCombine combine)
	{
		PhysicMaterial material = c.material;
		material.dynamicFriction = dynamicF;
		material.staticFriction = staticF;
		material.frictionCombine = combine;
	}

	private void ResetAllCollidersFriction()
	{
		Collider[] array = planeColliders;
		foreach (Collider c in array)
		{
			SetColliderFriction(c, 0.6f, 0.6f, PhysicMaterialCombine.Average);
		}
	}

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		fixedUpdateCount++;
		if (fixedUpdateCount > 99999)
		{
			fixedUpdateCount = 0;
		}
		if (fixedUpdateCount % 10 == 0 && (radius < maxRadius || cachedRadius != radius))
		{
			cachedRadius = radius;
			if (frozenCenterIndex == 0)
			{
				UpdateCollidersFriction(frozenCenterADistances);
			}
			else if (frozenCenterIndex == 1)
			{
				UpdateCollidersFriction(frozenCenterBDistances);
			}
			else if (frozenCenterIndex == 2)
			{
				UpdateCollidersFriction(frozenCenterCDistances);
			}
			else
			{
				UpdateCollidersFriction(frozenCenterDDistances);
			}
		}
	}

	private void UpdateCollidersFriction(float[] distances)
	{
		float a = gradientRange;
		float num = -1f / Mathf.Max(a, 0.005f);
		float num2 = (0f - num) * radius;
		for (int i = 0; i < distances.Length; i++)
		{
			float t = Mathf.Pow(Mathf.Clamp(num * distances[i] + num2, 0f, 1f), 3f);
			float num3 = Mathf.Lerp(minFriction, 0.6f, t);
			SetColliderFriction(planeColliders[i], num3, (num3 <= minFriction) ? Mathf.Max(num3 - minFriction, 0f) : num3, (!(num3 >= 0.6f)) ? PhysicMaterialCombine.Minimum : PhysicMaterialCombine.Average);
		}
	}
}
