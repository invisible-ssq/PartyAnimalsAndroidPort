using System.Collections.Generic;
using Character;
using UnityEngine;

public class LastStandKnockOut : MonoBehaviour
{
	public List<GameObject> TheThings = new List<GameObject>();

	private Dictionary<MainController, int> m_CharaInHarvester = new Dictionary<MainController, int>();

	public int PlayersAlive;

	public float SpawnThingsCountDown = 30f;

	public bool TeleportToStage = false;

	public bool TeleportBack = false;

	public float SoundWaveForce;

	private void OnTriggerEnter(Collider other)
	{
		if (!(other != null) || !other.name.StartsWith("Green"))
		{
			return;
		}
		MainController component = other.transform.root.GetComponent<MainController>();
		if (component != null)
		{
			if (!m_CharaInHarvester.ContainsKey(component))
			{
				m_CharaInHarvester.Add(component, 1);
			}
			else
			{
				m_CharaInHarvester[component]++;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!(other != null) || !other.name.StartsWith("Green"))
		{
			return;
		}
		MainController component = other.transform.root.GetComponent<MainController>();
		if (component != null)
		{
			m_CharaInHarvester[component]--;
			if (m_CharaInHarvester[component] == 0)
			{
				m_CharaInHarvester.Remove(component);
			}
		}
	}

	private void Update()
	{
		STCD();
		PlayersAlive = 0;
		foreach (MainController key in m_CharaInHarvester.Keys)
		{
			if (key.healthForDisplay > 0)
			{
				PlayersAlive++;
			}
		}
		if (SpawnThingsCountDown <= 10f && !TeleportToStage)
		{
			for (int i = 0; i < PlayersAlive - 1; i++)
			{
				TheThings[i].GetComponent<TheTablets>().TeleportToStage();
			}
			TeleportToStage = true;
		}
		else if ((double)SpawnThingsCountDown <= 0.2 && SpawnThingsCountDown > 0f)
		{
			if (SoundWaveForce == 0f)
			{
				SoundWaveForce = 50f;
			}
			else
			{
				SoundWaveForce -= 3f;
			}
			for (int j = 0; j < PlayersAlive - 1; j++)
			{
				TheThings[j].GetComponent<TheTablets>().AntiForce = SoundWaveForce;
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.GetComponent<Rigidbody>() != null)
		{
			if (other.name.StartsWith("GreenFist"))
			{
				other.GetComponent<Rigidbody>().AddForce(new Vector3(0f, -0.2f, 1f) * SoundWaveForce, ForceMode.Impulse);
			}
			if (other.name.StartsWith("Rock"))
			{
				other.GetComponent<Rigidbody>().AddForce(new Vector3(0f, -0.3f, 1f) * SoundWaveForce * 6f, ForceMode.Impulse);
			}
		}
	}

	private void STCD()
	{
		if (SpawnThingsCountDown >= 0f && PlayersAlive > 1)
		{
			SpawnThingsCountDown -= Time.deltaTime;
			TeleportBack = false;
			return;
		}
		SpawnThingsCountDown = 30f;
		TeleportToStage = false;
		SoundWaveForce = 0f;
		if (!TeleportBack)
		{
			for (int i = 0; i < TheThings.Count; i++)
			{
				TheThings[i].GetComponent<TheTablets>().AntiForce = 0f;
				TheThings[i].GetComponent<TheTablets>().TeleportBack();
			}
			TeleportBack = true;
		}
	}
}
