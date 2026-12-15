using System.Linq;
using Character;
using UnityEngine;

public class FillMugWithBeer : PropGrabMonitor
{
	public GameObject Foam;

	private Rigidbody m_Rb;

	public int Score;

	[SyncField]
	public float BeerVaporized;

	private void Start()
	{
		m_Rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (BeerVaporized > 0f)
		{
			if (m_GrabbingChars.Count == 1)
			{
				BeerVaporized -= Time.deltaTime;
				MainController mainController = m_GrabbingChars.Keys.FirstOrDefault();
				if (mainController != null && BeerVaporized <= 0f)
				{
					if (mainController.maxPowerMultiByDrink > 1f)
					{
						mainController.InstantKnockOut();
					}
					mainController.maxPowerMultiByDrink = 2f;
					mainController.maxPowerMultiByDrinkDuration = 60f;
					ProtoGameController.singleton?.AddScoreToPlayer(mainController, Score);
				}
			}
			Foam.SetActive(value: true);
		}
		else
		{
			Foam.SetActive(value: false);
		}
	}

	public void GreenFixedUpdate()
	{
		if (BeerVaporized > 0f && m_GrabbingChars.Count == 1)
		{
			MainController mainController = m_GrabbingChars.Keys.FirstOrDefault();
			m_Rb.AddForce((mainController.skeletonHead01.position - m_Rb.position) * 100f, ForceMode.Force);
		}
	}
}
