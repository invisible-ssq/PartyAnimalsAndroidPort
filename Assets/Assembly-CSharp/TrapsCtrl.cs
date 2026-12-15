using System.Collections.Generic;
using UnityEngine;

public class TrapsCtrl : MonoBehaviour
{
	public List<GameObject> groundTraps;

	public List<GameObject> wallTraps;

	public float countDown = 7f;

	public float countDown2 = 7f;

	public int trigger = 0;

	public int trigger2 = 0;

	public bool isActive = true;

	public bool isActive2 = true;

	private void Start()
	{
	}

	public static void Shuffle(List<GameObject> ts)
	{
		int count = ts.Count;
		int num = count - 1;
		for (int i = 0; i < num; i++)
		{
			int index = Random.Range(i, count);
			GameObject value = ts[i];
			ts[i] = ts[index];
			ts[index] = value;
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			countDown -= Time.deltaTime;
			countDown2 -= Time.deltaTime;
		}
		if (countDown <= 0f)
		{
			countDown = 10f;
			trigger++;
			isActive = true;
			Shuffle(groundTraps);
		}
		if (countDown2 <= 0f)
		{
			countDown2 = 30f;
			trigger2++;
			isActive2 = true;
		}
		if (trigger >= 9)
		{
			trigger = 9;
		}
		if (trigger2 > 3)
		{
			trigger2 = 1;
		}
		if (isActive)
		{
			for (int i = 0; i < trigger; i++)
			{
				groundTraps[i].GetComponent<SpearCtrl>().enabled = true;
				if (groundTraps[i].GetComponent<SpearCtrl>().countDown >= 11.8f)
				{
					groundTraps[i].GetComponent<SpearCtrl>().enabled = false;
					groundTraps[i].transform.position = new Vector3(groundTraps[i].transform.position.x, -1.5f, groundTraps[i].transform.position.z);
					groundTraps[i].GetComponent<SpearCtrl>().countDown = 0f;
					isActive = false;
				}
			}
		}
		if (trigger2 == 1 && isActive2)
		{
			wallTraps[0].GetComponent<SpearCtrl2>().enabled = true;
			if (wallTraps[0].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[1].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[0].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[1].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[2].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[1].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[2].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[3].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[2].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[3].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[4].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[3].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[4].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[4].GetComponent<SpearCtrl2>().enabled = false;
				isActive2 = false;
				foreach (GameObject wallTrap in wallTraps)
				{
					wallTrap.GetComponent<SpearCtrl2>().timer = 0f;
					wallTrap.GetComponent<SpearCtrl2>().countDown = 0f;
				}
			}
		}
		if (trigger2 == 2 && isActive2)
		{
			wallTraps[4].GetComponent<SpearCtrl2>().enabled = true;
			if (wallTraps[4].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[3].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[4].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[3].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[2].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[3].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[2].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[1].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[2].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[1].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[0].GetComponent<SpearCtrl2>().enabled = true;
				wallTraps[1].GetComponent<SpearCtrl2>().enabled = false;
			}
			if (wallTraps[0].GetComponent<SpearCtrl2>().timer >= 0.99f)
			{
				wallTraps[0].GetComponent<SpearCtrl2>().enabled = false;
				isActive2 = false;
				foreach (GameObject wallTrap2 in wallTraps)
				{
					wallTrap2.GetComponent<SpearCtrl2>().timer = 0f;
					wallTrap2.GetComponent<SpearCtrl2>().countDown = 0f;
				}
			}
		}
		if (trigger2 != 3 || !isActive2)
		{
			return;
		}
		wallTraps[2].GetComponent<SpearCtrl2>().enabled = true;
		if (wallTraps[2].GetComponent<SpearCtrl2>().timer >= 0.99f)
		{
			wallTraps[1].GetComponent<SpearCtrl2>().enabled = true;
			wallTraps[3].GetComponent<SpearCtrl2>().enabled = true;
			wallTraps[2].GetComponent<SpearCtrl2>().enabled = false;
		}
		if (wallTraps[3].GetComponent<SpearCtrl2>().timer >= 0.99f)
		{
			wallTraps[1].GetComponent<SpearCtrl2>().enabled = false;
			wallTraps[3].GetComponent<SpearCtrl2>().enabled = false;
			wallTraps[0].GetComponent<SpearCtrl2>().enabled = true;
			wallTraps[4].GetComponent<SpearCtrl2>().enabled = true;
		}
		if (!(wallTraps[4].GetComponent<SpearCtrl2>().timer >= 0.99f))
		{
			return;
		}
		wallTraps[0].GetComponent<SpearCtrl2>().enabled = false;
		wallTraps[4].GetComponent<SpearCtrl2>().enabled = false;
		isActive2 = false;
		foreach (GameObject wallTrap3 in wallTraps)
		{
			wallTrap3.GetComponent<SpearCtrl2>().timer = 0f;
			wallTrap3.GetComponent<SpearCtrl2>().countDown = 0f;
		}
	}
}
