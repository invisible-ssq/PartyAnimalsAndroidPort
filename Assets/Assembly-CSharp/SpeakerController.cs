using System.Collections.Generic;
using Character;
using UnityEngine;

public class SpeakerController : MonoBehaviour, IInteractiveObject
{
	public enum YQOccupied
	{
		Team1 = 1,
		Team2 = -1,
		None = 0
	}

	public List<GameObject> Speakers;

	public bool isMic = false;

	public bool isDrumKit = false;

	public bool isGuitar = false;

	public bool isBase = false;

	public static YQOccupied DrumKitOccupied;

	public static YQOccupied GuitarOccupied;

	public static YQOccupied BaseOccupied;

	public float Team1ScoreTick;

	public float Team2ScoreTick;

	public float playercount;

	public int Team1Count;

	public int Team2Count;

	public void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHead") && isMic)
		{
			if (other.GetComponentInParent<MainController>().teamIndex == 1)
			{
				Team1Count++;
			}
			if (other.GetComponentInParent<MainController>().teamIndex == 2)
			{
				Team2Count++;
			}
			playercount += 1f;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHead") && isMic)
		{
			if (other.GetComponentInParent<MainController>().teamIndex == 1)
			{
				Team1Count--;
			}
			if (other.GetComponentInParent<MainController>().teamIndex == 2)
			{
				Team2Count--;
			}
			playercount -= 1f;
		}
	}

	private void Update()
	{
		if (isMic)
		{
			if (Team1ScoreTick >= 1f)
			{
				if (Team1Count == 1 && playercount == 1f)
				{
					SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 1);
				}
				if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) >= 100)
				{
					ScrambleGameController.singleton.TeamWin(1);
				}
				Team1ScoreTick = 0f + 0.25f * (float)DrumKitOccupied + 0.25f * (float)GuitarOccupied + 0.25f * (float)BaseOccupied;
			}
			else
			{
				Team1ScoreTick += Time.deltaTime;
			}
			if (Team2ScoreTick <= -1f)
			{
				if (Team2Count == 1 && playercount == 1f)
				{
					SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 1);
				}
				if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) >= 100)
				{
					ScrambleGameController.singleton.TeamWin(2);
				}
				Team2ScoreTick = 0f + 0.25f * (float)DrumKitOccupied + 0.25f * (float)GuitarOccupied + 0.25f * (float)BaseOccupied;
			}
			else
			{
				Team2ScoreTick -= Time.deltaTime;
			}
			if (playercount == 1f)
			{
				foreach (GameObject speaker in Speakers)
				{
					speaker.GetComponent<StereoSpeaker>().isSinging = true;
				}
			}
			else
			{
				foreach (GameObject speaker2 in Speakers)
				{
					speaker2.GetComponent<StereoSpeaker>().isSinging = false;
				}
			}
		}
		if (isGuitar)
		{
			if (GetComponent<Rigidbody>().velocity.magnitude > 20f)
			{
				foreach (GameObject speaker3 in Speakers)
				{
					speaker3.GetComponent<StereoSpeaker>().TimePeriod = 1f;
					speaker3.GetComponent<StereoSpeaker>().ShockwaveTweak += 0.1f;
				}
			}
			if (GetComponent<Weapon>().Owner != null)
			{
				if (GetComponent<Weapon>().Owner.GetComponent<MainController>().teamIndex == 1)
				{
					GuitarOccupied = YQOccupied.Team1;
				}
				else if (GetComponent<Weapon>().Owner.GetComponent<MainController>().teamIndex == 2)
				{
					GuitarOccupied = YQOccupied.Team2;
				}
			}
			else
			{
				GuitarOccupied = YQOccupied.None;
			}
		}
		if (!isBase)
		{
			return;
		}
		if (GetComponent<Rigidbody>().velocity.magnitude > 20f)
		{
			foreach (GameObject speaker4 in Speakers)
			{
				speaker4.GetComponent<StereoSpeaker>().TimePeriod = 1f;
				speaker4.GetComponent<StereoSpeaker>().ShockwaveTweak += 0.1f;
			}
		}
		if (GetComponent<Weapon>().Owner != null)
		{
			if (GetComponent<Weapon>().Owner.GetComponent<MainController>().teamIndex == 1)
			{
				BaseOccupied = YQOccupied.Team1;
			}
			else if (GetComponent<Weapon>().Owner.GetComponent<MainController>().teamIndex == 2)
			{
				BaseOccupied = YQOccupied.Team2;
			}
		}
		else
		{
			BaseOccupied = YQOccupied.None;
		}
	}

	public void GrabBy(GameObject ALNFNCOKMKE, bool PIDMALPFDDE)
	{
	}

	public void UngrabBy(GameObject ALNFNCOKMKE, bool PIDMALPFDDE)
	{
	}

	public void HitBy(GameObject Attacker, AttackType AT, WeaponType Weapon, Vector3 AttackPos)
	{
		if (isDrumKit)
		{
			if (Attacker.GetComponent<MainController>().teamIndex == 1)
			{
				DrumKitOccupied = YQOccupied.Team1;
			}
			else if (Attacker.GetComponent<MainController>().teamIndex == 2)
			{
				DrumKitOccupied = YQOccupied.Team2;
			}
		}
	}

	public void ThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}

	public void ReadyToThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision == null || !(collision.relativeVelocity.magnitude > 13f) || !isDrumKit)
		{
			return;
		}
		foreach (GameObject speaker in Speakers)
		{
			speaker.GetComponent<StereoSpeaker>().TimePeriod = 0.25f;
			speaker.GetComponent<StereoSpeaker>().ShockwaveTweak += collision.relativeVelocity.magnitude / 100f;
		}
	}
}
