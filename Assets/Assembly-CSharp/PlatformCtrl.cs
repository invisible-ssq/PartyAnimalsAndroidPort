using System.Collections.Generic;
using UnityEngine;

public class PlatformCtrl : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public GameObject joint1;

	public GameObject joint2;

	public GameObject joint3;

	public List<Quaternion> platformRotation;

	public List<Vector3> platformPos;

	public List<GameObject> platforms;

	public List<GameObject> joints;

	public float countDown = 180f;

	private void Start()
	{
		foreach (GameObject platform in platforms)
		{
			platformPos.Add(platform.transform.position);
			platformRotation.Add(platform.transform.rotation);
		}
		joints.Add(joint1);
		joints.Add(joint2);
		joints.Add(joint3);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			countDown -= Time.deltaTime;
			if (countDown <= 150f && countDown > 90f)
			{
				joint1.SetActive(value: false);
			}
			if (countDown <= 70f && countDown > 60f)
			{
				joint2.SetActive(value: false);
			}
			if (countDown <= 60f)
			{
				joint3.SetActive(value: false);
			}
		}
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState != 0)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			joints[i].SetActive(value: true);
		}
		for (int j = 0; j < platforms.Count; j++)
		{
			Rigidbody[] componentsInChildren = platforms[j].GetComponentsInChildren<Rigidbody>();
			foreach (Rigidbody rigidbody in componentsInChildren)
			{
				rigidbody.velocity = Vector3.zero;
			}
			platforms[j].transform.position = platformPos[j];
			platforms[j].transform.rotation = platformRotation[j];
		}
		countDown = 180f;
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
