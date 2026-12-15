using UnityEngine;

public class GenerateElectricity : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public bool canGenerateElectricity = false;

	private ElectricStates m_es;

	private readonly ElectricUnit eu = new ElectricUnit();

	private ElectricStates es
	{
		get
		{
			if (m_es == null)
			{
				m_es = GetComponent<ElectricStates>();
			}
			return m_es;
		}
	}

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (canGenerateElectricity)
		{
			es.ConductElectricity(eu);
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}
}
