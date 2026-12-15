using System;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class LobbyColliderRoot : SingletonMonoBehaviour<LobbyColliderRoot>, GameStateManager.IGamePhaseChangeCallBacks
{
	private Dictionary<MainController, int> m_CharacterPositionDic = new Dictionary<MainController, int>();

	private Queue<int> m_ValidChildIndex = new Queue<int>();

	private List<GameObject> m_originPlatform = new List<GameObject>();

	private int m_currentExpandLevel = 0;

	private const float LevelHeight = 4f;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			m_ValidChildIndex.Enqueue(i);
			m_originPlatform.Add(base.transform.GetChild(i).gameObject);
		}
		m_CharacterPositionDic.Clear();
	}

	private void Start()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_ValidChildIndex.Clear();
		m_CharacterPositionDic.Clear();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	public int GetNextValidTransform(out Vector3 position, out Quaternion rotation)
	{
		if (m_ValidChildIndex.Count > 0)
		{
			int num = m_ValidChildIndex.Dequeue();
			Transform child = base.transform.GetChild(num);
			position = child.position;
			rotation = child.rotation;
			return num;
		}
		Expand();
		return GetNextValidTransform(out position, out rotation);
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	public void SetCharacterPositionIndex(MainController mainController, int index)
	{
		m_CharacterPositionDic.Add(mainController, index);
	}

	public void GetCharacterPosition(MainController mainController, out Vector3 position)
	{
		if (mainController != null && m_CharacterPositionDic.TryGetValue(mainController, out var value))
		{
			Transform child = base.transform.GetChild(value);
			position = child.position;
		}
		else
		{
			position = Vector3.zero;
		}
	}

	public void ReleasePosition(MainController mainController)
	{
		if (m_CharacterPositionDic.TryGetValue(mainController, out var value))
		{
			m_CharacterPositionDic.Remove(mainController);
			m_ValidChildIndex.Enqueue(value);
		}
	}

	private void Expand()
	{
		if (m_originPlatform.Count == 0)
		{
			throw new Exception("Error");
		}
		m_currentExpandLevel++;
		for (int i = 0; i < m_originPlatform.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_originPlatform[i]);
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.y += 4f * (float)m_currentExpandLevel;
			gameObject.transform.localPosition = localPosition;
			m_ValidChildIndex.Enqueue(m_originPlatform.Count * m_currentExpandLevel + i);
		}
	}
}
