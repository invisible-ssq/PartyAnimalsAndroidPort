using System.Collections.Generic;
using UnityEngine;

public class CrackingIce : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public List<SycnIce> OutterLayer;

	public List<SycnIce> MidLayer;

	public List<SycnIce> InnerLayer;

	public Quaternion CentralIceOrgRot;

	public Vector3 CentralIceOrgPos;

	public GameObject floatingICE;

	public int CrackingIceIndex;

	public float BreakCounter;

	private void Awake()
	{
	}

	private void Start()
	{
		floatingICE = base.gameObject;
		CentralIceOrgPos = base.transform.position;
		CentralIceOrgRot = base.transform.rotation;
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnDestroy()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			BreakCounter -= Time.deltaTime;
		}
		if (BreakCounter > 0f)
		{
			return;
		}
		if (OutterLayer.Count > 0)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				CrackingIceIndex = Random.Range(0, OutterLayer.Count);
			}
			OutterLayer[CrackingIceIndex].isCracking = true;
			OutterLayer.RemoveAt(CrackingIceIndex);
			BreakCounter = 3f;
		}
		else if (MidLayer.Count > 0)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				CrackingIceIndex = Random.Range(0, MidLayer.Count);
			}
			MidLayer[CrackingIceIndex].isCracking = true;
			MidLayer.RemoveAt(CrackingIceIndex);
			BreakCounter = 4f;
		}
		else if (InnerLayer.Count > 0)
		{
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				CrackingIceIndex = Random.Range(0, InnerLayer.Count);
			}
			InnerLayer[CrackingIceIndex].isCracking = true;
			InnerLayer.RemoveAt(CrackingIceIndex);
			BreakCounter = 5f;
		}
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Ending && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			Object.Destroy(floatingICE, 1f);
			floatingICE = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("floatingice", "FloatingIcePlatform", "floatingIcePlatform");
			BreakCounter = 15f;
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
