using System.Collections.Generic;
using UnityEngine;

public class FadeObjectTarget : MonoBehaviour
{
	public Renderer[] renderers;

	public FadeObjectTarget[] extraFadeTargets;

	[HideInInspector]
	public List<FadeObjectMeshrendererManager> noneEmptyMeshrendererManagers;

	[HideInInspector]
	public int collidersCollidedWithCameraCount = 0;

	private LayerMask m_HideOBjectsLayer;

	private bool m_IsPreviewing;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Object.Destroy(this);
		}
		if (renderers == null)
		{
			return;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderers[i] != null)
			{
				FadeObjectMeshrendererManager fadeObjectMeshrendererManager = renderers[i].gameObject.AddComponent<FadeObjectMeshrendererManager>();
				fadeObjectMeshrendererManager.fadeObjMeshRenderer = renderers[i];
				fadeObjectMeshrendererManager.fadeObjMaterialPropertyBlock = new MaterialPropertyBlock();
				FadeObjectSystem.Add(fadeObjectMeshrendererManager);
				noneEmptyMeshrendererManagers.Add(fadeObjectMeshrendererManager);
			}
		}
	}

	private void Start()
	{
		m_HideOBjectsLayer = LayerMask.NameToLayer("HideObjects");
	}

	public void OnDisable()
	{
		for (int i = 0; i < noneEmptyMeshrendererManagers.Count; i++)
		{
			FadeObjectMeshrendererManager fadeObjectMeshrendererManager = noneEmptyMeshrendererManagers[i];
			FadeObjectSystem.Remove(fadeObjectMeshrendererManager);
			Object.Destroy(fadeObjectMeshrendererManager);
		}
	}

	public void OnDestroy()
	{
		for (int i = 0; i < noneEmptyMeshrendererManagers.Count; i++)
		{
			FadeObjectMeshrendererManager fadeObjectMeshrendererManager = noneEmptyMeshrendererManagers[i];
			FadeObjectSystem.Remove(fadeObjectMeshrendererManager);
			Object.Destroy(fadeObjectMeshrendererManager);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		GameStateManager singleton = SingletonMonoBehaviour<GameStateManager>.singleton;
		if ((object)singleton == null || singleton.currentGameState != GameStateManager.GameState.Ongoing || other.gameObject.layer != (int)m_HideOBjectsLayer)
		{
			return;
		}
		collidersCollidedWithCameraCount++;
		if (collidersCollidedWithCameraCount != 1)
		{
			return;
		}
		for (int i = 0; i < noneEmptyMeshrendererManagers.Count; i++)
		{
			noneEmptyMeshrendererManagers[i].fadeObjMeshrendererAccumulator++;
		}
		if (extraFadeTargets == null)
		{
			return;
		}
		for (int j = 0; j < extraFadeTargets.Length; j++)
		{
			if (extraFadeTargets[j] != null)
			{
				for (int k = 0; k < extraFadeTargets[j].noneEmptyMeshrendererManagers.Count; k++)
				{
					extraFadeTargets[j].noneEmptyMeshrendererManagers[k].fadeObjMeshrendererAccumulator++;
				}
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		GameStateManager singleton = SingletonMonoBehaviour<GameStateManager>.singleton;
		if ((object)singleton == null || singleton.currentGameState != GameStateManager.GameState.Ongoing || other.gameObject.layer != (int)m_HideOBjectsLayer)
		{
			return;
		}
		collidersCollidedWithCameraCount--;
		if (collidersCollidedWithCameraCount != 0)
		{
			return;
		}
		for (int i = 0; i < noneEmptyMeshrendererManagers.Count; i++)
		{
			noneEmptyMeshrendererManagers[i].fadeObjMeshrendererAccumulator--;
		}
		if (extraFadeTargets == null)
		{
			return;
		}
		for (int j = 0; j < extraFadeTargets.Length; j++)
		{
			if (extraFadeTargets[j] != null)
			{
				for (int k = 0; k < extraFadeTargets[j].noneEmptyMeshrendererManagers.Count; k++)
				{
					extraFadeTargets[j].noneEmptyMeshrendererManagers[k].fadeObjMeshrendererAccumulator--;
				}
			}
		}
	}
}
