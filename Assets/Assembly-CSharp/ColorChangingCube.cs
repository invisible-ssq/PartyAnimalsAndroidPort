using UnityEngine;

public class ColorChangingCube : NetworkBehaviour
{
	public int RedScore;

	public int BlueScore;

	public int GreenScore;

	public int YellowScore;

	public int ZoneCount;

	[SyncField]
	public int TeamColor = 0;

	public float ScoreTick;

	public GameObject Harvester;

	public GameObject RedPanel;

	public GameObject BluePanel;

	public GameObject GreenPanel;

	public GameObject YellowPanel;

	private void OnTriggerEnter(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null)
		{
			if (other.transform.parent.name.StartsWith("TeamRed"))
			{
				RedScore++;
			}
			if (other.transform.parent.name.StartsWith("TeamBlue"))
			{
				BlueScore++;
			}
			if (other.transform.parent.name.StartsWith("TeamYellow"))
			{
				YellowScore++;
			}
			if (other.transform.parent.name.StartsWith("TeamGreen"))
			{
				GreenScore++;
			}
			if (other.transform.parent.name.StartsWith("Team"))
			{
				ZoneCount++;
			}
			if (other.transform.parent.name.StartsWith("FTeamRed") && TeamColor == 1)
			{
				other.GetComponentInParent<TargetFollower>().ThisChara.maxPowerMultiByMechanics = 3f;
			}
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null && other.transform.parent.name.StartsWith("FTeam") && other.GetComponentInParent<TargetFollower>().ThisChara != null)
		{
			if (other.transform.parent.name.StartsWith("FTeamRed") && TeamColor == 1)
			{
				other.GetComponentInParent<TargetFollower>().ThisChara.maxPowerMultiByMechanics = 3f;
			}
			else if (other.transform.parent.name.StartsWith("FTeamBlue") && TeamColor == 2)
			{
				other.GetComponentInParent<TargetFollower>().ThisChara.maxPowerMultiByMechanics = 3f;
			}
			else if (other.transform.parent.name.StartsWith("FTeamGreen") && TeamColor == 3)
			{
				other.GetComponentInParent<TargetFollower>().ThisChara.maxPowerMultiByMechanics = 3f;
			}
			else if (other.transform.parent.name.StartsWith("FTeamYellow") && TeamColor == 4)
			{
				other.GetComponentInParent<TargetFollower>().ThisChara.maxPowerMultiByMechanics = 3f;
			}
			else if (other.GetComponentInParent<TargetFollower>() != null)
			{
				other.GetComponentInParent<TargetFollower>().ThisChara.maxPowerMultiByMechanics = 1f;
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && other != null)
		{
			if (other.transform.parent.name.StartsWith("TeamRed"))
			{
				RedScore--;
			}
			if (other.transform.parent.name.StartsWith("TeamBlue"))
			{
				BlueScore--;
			}
			if (other.transform.parent.name.StartsWith("TeamYellow"))
			{
				YellowScore--;
			}
			if (other.transform.parent.name.StartsWith("TeamGreen"))
			{
				GreenScore--;
			}
			if (other.transform.parent.name.StartsWith("Team"))
			{
				ZoneCount--;
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<ScoreBoardSystem>.singleton.GameEnds)
		{
			if (RedScore >= 1 && ZoneCount < 2)
			{
				TeamColor = 1;
			}
			if (BlueScore >= 1 && ZoneCount < 2)
			{
				TeamColor = 2;
			}
			if (GreenScore >= 1 && ZoneCount < 2)
			{
				TeamColor = 3;
			}
			if (YellowScore >= 1 && ZoneCount < 2)
			{
				TeamColor = 4;
			}
			if (ScoreTick <= 0f)
			{
				switch (TeamColor)
				{
				case 0:
					ScoreTick = 5f;
					return;
				case 1:
					SingletonMonoBehaviour<ScoreBoardSystem>.singleton.TRedScore++;
					ScoreTick = 5f;
					return;
				case 2:
					SingletonMonoBehaviour<ScoreBoardSystem>.singleton.TBlueScore++;
					ScoreTick = 5f;
					return;
				case 3:
					SingletonMonoBehaviour<ScoreBoardSystem>.singleton.TGreenScore++;
					ScoreTick = 5f;
					return;
				case 4:
					SingletonMonoBehaviour<ScoreBoardSystem>.singleton.TYellowScore++;
					ScoreTick = 5f;
					return;
				}
			}
			else
			{
				ScoreTick -= Time.deltaTime;
			}
		}
		switch (TeamColor)
		{
		case 0:
			RedPanel.SetActive(value: false);
			BluePanel.SetActive(value: false);
			GreenPanel.SetActive(value: false);
			YellowPanel.SetActive(value: false);
			break;
		case 1:
			RedPanel.SetActive(value: true);
			BluePanel.SetActive(value: false);
			GreenPanel.SetActive(value: false);
			YellowPanel.SetActive(value: false);
			break;
		case 2:
			RedPanel.SetActive(value: false);
			BluePanel.SetActive(value: true);
			GreenPanel.SetActive(value: false);
			YellowPanel.SetActive(value: false);
			break;
		case 3:
			RedPanel.SetActive(value: false);
			BluePanel.SetActive(value: false);
			GreenPanel.SetActive(value: true);
			YellowPanel.SetActive(value: false);
			break;
		case 4:
			RedPanel.SetActive(value: false);
			BluePanel.SetActive(value: false);
			GreenPanel.SetActive(value: false);
			YellowPanel.SetActive(value: true);
			break;
		}
	}
}
