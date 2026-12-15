using Character;
using UnityEngine;

public class ArcadeController : NetworkBehaviour, IInteractiveObject
{
	public GameObject Rock;

	public GameObject Paper;

	public GameObject Scissors;

	public GameObject Defender;

	public GameObject LaserBeam;

	public MainController MC;

	public int SelectCounter;

	[SyncField]
	public int Selector;

	public float KeyReactDelay;

	public int TeamNum;

	public float LaserCD;

	private void Start()
	{
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		if (MC != null)
		{
			if (MC.inputData.moveX > 0f)
			{
				KeyReactDelay += 0.1f;
				if (KeyReactDelay > 1f)
				{
					if (Defender.transform.position.x < 5f)
					{
						Defender.transform.position += new Vector3(0.1f, 0f, 0f);
					}
					SelectCounter++;
				}
			}
			else if (MC.inputData.moveX < 0f)
			{
				KeyReactDelay += 0.1f;
				if (KeyReactDelay > 1f)
				{
					if (Defender.transform.position.x > -5f)
					{
						Defender.transform.position -= new Vector3(0.1f, 0f, 0f);
					}
					SelectCounter--;
				}
			}
			if (MC.inputData.jump && LaserCD <= 0f)
			{
				LaserBeam.transform.position = Defender.transform.position;
				LaserCD = 3f;
			}
			if (KeyReactDelay > 1f)
			{
				KeyReactDelay = 0f;
			}
			Selector = Mathf.Abs(SelectCounter % 3);
		}
		LaserBeam.transform.position += new Vector3(0f, 0f, 0.1f);
		if (LaserCD > 0f)
		{
			LaserCD -= Time.deltaTime;
		}
	}

	public void GrabBy(GameObject Grabber, bool isLeft)
	{
		if (Grabber.GetComponent<MainController>().teamIndex == TeamNum && MC == null)
		{
			MC = Grabber.GetComponent<MainController>();
		}
	}

	public void UngrabBy(GameObject Releaser, bool isLeft)
	{
		if (MC == Releaser.GetComponent<MainController>())
		{
			MC = null;
		}
	}

	public void HitBy(GameObject ALNFNCOKMKE, AttackType HHBDGMIGEBB, WeaponType GJNLHGOGGMG, Vector3 ICLGIBNBOGF)
	{
	}

	public void ThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}

	public void ReadyToThrowBy(PhysicCharacterController IKJEAPOOCKL)
	{
	}
}
