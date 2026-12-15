using UnityEngine;

public class ShowGlassBreakSound : MonoBehaviour
{
	public string showGlassBreakSound;

	private bool m_HasBroken;

	private void OnCollisionEnter(Collision collision)
	{
		if (!m_HasBroken && !(SingletonMonoBehaviour<TutorialLevelManager>.singleton == null) && (SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentInRoom == 4 || SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentInRoom == 6))
		{
			PlayShowGlassBreakSound();
			m_HasBroken = true;
		}
	}

	private void PlayShowGlassBreakSound()
	{
		if (!(showGlassBreakSound == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			float paramValue = Random.Range(0.8f, 0.99f);
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(showGlassBreakSound, base.transform, "Intensity", paramValue);
		}
	}
}
