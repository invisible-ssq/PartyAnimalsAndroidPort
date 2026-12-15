using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingCashManager : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public List<GameObject> moneyPrefabs;

	public float spawnRadius;

	private readonly List<FallingCash> m_FallingMoneys = new List<FallingCash>();

	public Vector3 windDirection = Vector3.forward;

	public float windStrength = 1f;

	private Transform m_MyTransform;

	public int moneyCount = 10;

	private float m_Wff = 0f;

	public int spawnCountPerSecond = 100;

	private bool m_IsSpawning;

	private Transform myTransform
	{
		get
		{
			if (m_MyTransform == null)
			{
				m_MyTransform = base.transform;
			}
			return m_MyTransform;
		}
	}

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void Start()
	{
		SpawnMoney();
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		for (int i = 0; i < m_FallingMoneys.Count; i++)
		{
			FallingCash fallingCash = m_FallingMoneys[i];
			fallingCash.CustomFixedUpdate(windDirection, windStrength);
		}
	}

	private void SpawnMoney()
	{
		m_IsSpawning = true;
		GreenBehaviour.StartGreenCoroutine(SpawnMoneyProcess(), this);
	}

	private IEnumerator SpawnMoneyProcess()
	{
		m_IsSpawning = true;
		int c = moneyCount;
		float a2 = 0f;
		while (c > 0)
		{
			a2 += (float)spawnCountPerSecond / 100f;
			int spawnCount = Mathf.Min(Mathf.CeilToInt(a2), c);
			a2 -= (float)spawnCount;
			if (spawnCount > 0)
			{
				for (int i = 0; i < spawnCount; i++)
				{
					InstantiateMoney();
					c--;
				}
			}
			yield return m_Wff;
		}
		m_IsSpawning = false;
	}

	private void InstantiateMoney()
	{
		int index = Random.Range(0, moneyPrefabs.Count);
		GameObject original = moneyPrefabs[index];
		GameObject key = Object.Instantiate(original, myTransform.position + Vector3.ProjectOnPlane(Random.insideUnitSphere * spawnRadius, Vector3.up), Quaternion.Euler(Random.onUnitSphere * 180f));
		m_FallingMoneys.Add(FallingCashLut.cashLut[key]);
	}
}
