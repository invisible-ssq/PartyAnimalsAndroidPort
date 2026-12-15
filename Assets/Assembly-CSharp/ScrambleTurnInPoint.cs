using System.Collections.Generic;
using Replay;
using UnityEngine;

public class ScrambleTurnInPoint : MonoBehaviour, ReplayManager.IVideoPlayCallbacks
{
	public string balloonScoreSound;

	public string bigJellydropsSound;

	public string smallJellydropsSound;

	public int team;

	public Transform recycleTarget;

	public int scoreCount = 0;

	public List<ShoppingBag> cubes;

	private bool m_IsReplayVideoPlaying = false;

	private void Start()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.AddVideoPlayCallbacks(this);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayManager>.singleton.RemoveVideoPlayCallback(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ShoppingBagChild component = other.gameObject.GetComponent<ShoppingBagChild>();
		if (!(component != null) || cubes.Contains(component.rootBag))
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (!m_IsReplayVideoPlaying)
			{
				PlayScoreSound(component.rootBag);
			}
		}
		else if (SingletonMonoBehaviour<ReplayManager>.singleton == null)
		{
			if (!component.GetComponent<Rigidbody>().isKinematic)
			{
				PlayScoreSound(component.rootBag);
			}
		}
		else if (!m_IsReplayVideoPlaying)
		{
			if (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
			{
				PlayScoreSound(component.rootBag);
			}
			else if (!component.GetComponent<Rigidbody>().isKinematic)
			{
				PlayScoreSound(component.rootBag);
			}
		}
		scoreCount += component.rootBag.point;
		cubes.Add(component.rootBag);
		Debug.Log($"[ScrambleTurnInPoint] OnTriggerEnter child.rootBag:{component.rootBag}");
		if (!component.rootBag.respawnAtStartPos)
		{
			component.rootBag.recycleTarget = recycleTarget;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		ShoppingBagChild component = other.gameObject.GetComponent<ShoppingBagChild>();
		if (component != null && cubes.Contains(component.rootBag))
		{
			scoreCount -= component.rootBag.point;
			cubes.Remove(component.rootBag);
			Debug.Log($"[ScrambleTurnInPoint] OnTriggerExit child.rootBag:{component.rootBag}");
		}
	}

	private void PlayScoreSound(ShoppingBag shoppingBag)
	{
		ScoreBag component = shoppingBag.GetComponent<ScoreBag>();
		if (component != null)
		{
			if (component.bagType == ScoreBag.BagType.TypeA)
			{
				PlaySmallJellydropsSound();
			}
			else if (component.bagType == ScoreBag.BagType.TypeB)
			{
				PlayBigJellydropsSound();
			}
		}
		else
		{
			PlayBalloonScoreSound();
		}
	}

	private void PlayBalloonScoreSound()
	{
		if (!(balloonScoreSound == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && !(SingletonMonoBehaviour<SoundManager>.singleton == null))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(balloonScoreSound);
		}
	}

	private void PlayBigJellydropsSound()
	{
		if (!(bigJellydropsSound == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && !(SingletonMonoBehaviour<SoundManager>.singleton == null))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(bigJellydropsSound);
		}
	}

	private void PlaySmallJellydropsSound()
	{
		if (!(smallJellydropsSound == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && !(SingletonMonoBehaviour<SoundManager>.singleton == null))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(smallJellydropsSound);
		}
	}

	void ReplayManager.IVideoPlayCallbacks.OnVideoPlayBegan()
	{
		m_IsReplayVideoPlaying = true;
	}

	void ReplayManager.IVideoPlayCallbacks.OnVideoPlayEnd()
	{
		m_IsReplayVideoPlaying = false;
	}
}
