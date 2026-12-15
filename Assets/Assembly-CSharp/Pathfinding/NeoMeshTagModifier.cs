using System;
using System.Collections;
using NeoAi;
using UnityEngine;

namespace Pathfinding;

public class NeoMeshTagModifier : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public static Action<NavMeshTag> onNavMeshTagChanged = null;

	public NavMeshTag curTag;

	protected Bounds m_Bounds;

	protected Collider m_Collider = null;

	protected IEnumerator m_Checker = null;

	protected float m_CheckerGap = 0.5f;

	protected bool m_CheckValid = false;

	[SerializeField]
	protected bool m_KeepDirty = false;

	private WaitForSeconds m_WaitForOneSeconds = new WaitForSeconds(1f);

	private WaitForSeconds m_WaitForCheckGapSeconds;

	public bool Dirty { get; set; }

	protected virtual Bounds BoundBox
	{
		get
		{
			if (Collider != null)
			{
				return Collider.bounds;
			}
			return default(Bounds);
		}
	}

	protected virtual Collider Collider
	{
		get
		{
			if (base.gameObject != null && m_Collider == null && this != null)
			{
				m_Collider = base.gameObject.GetComponent<BoxCollider>();
			}
			return m_Collider;
		}
	}

	protected virtual void Awake()
	{
		Dirty = true;
		m_Checker = Checker();
		m_WaitForCheckGapSeconds = new WaitForSeconds(m_CheckerGap);
	}

	private void OnEnable()
	{
		StartCoroutine(OnEnableAsync());
	}

	private IEnumerator OnEnableAsync()
	{
		while (SingletonMonoBehaviour<GameStateManager>.singleton == null)
		{
			yield return new WaitForSeconds(1f);
		}
		if (base.enabled && SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
			NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded = (Action<string>)Delegate.Combine(NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded, new Action<string>(OnNavMeshAndHeightMapLoaded));
			StartCoroutine(m_Checker);
		}
	}

	private void OnDisable()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded = (Action<string>)Delegate.Remove(NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded, new Action<string>(OnNavMeshAndHeightMapLoaded));
		StopCoroutine(m_Checker);
	}

	protected IEnumerator Checker()
	{
		while (true)
		{
			if (!m_CheckValid)
			{
				yield return m_WaitForOneSeconds;
				continue;
			}
			if (m_WaitForCheckGapSeconds != null)
			{
				yield return m_WaitForCheckGapSeconds;
			}
			else
			{
				yield return m_WaitForOneSeconds;
			}
			SetState();
		}
	}

	protected void OnNavMeshAndHeightMapLoaded(string assetFixSceneName)
	{
		Dirty = true;
	}

	public virtual void SetState()
	{
		if (!Dirty || AstarPath.active == null || Collider == null)
		{
			return;
		}
		GraphUpdateObject graphUpdateObject = new GraphUpdateObject(BoundBox);
		int num = (int)curTag;
		if (num > 31)
		{
			Debug.LogError("tag > 31");
			return;
		}
		graphUpdateObject.modifyTag = true;
		graphUpdateObject.setTag = num;
		graphUpdateObject.updatePhysics = false;
		AstarPath.active.UpdateGraphs(graphUpdateObject);
		if (!m_KeepDirty)
		{
			Collider.enabled = false;
			Dirty = false;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		HandleCurrentGameState(gameState);
	}

	public virtual void HandleCurrentGameState(GameStateManager.GameState gameState)
	{
		m_CheckValid = gameState == GameStateManager.GameState.Ongoing;
	}
}
