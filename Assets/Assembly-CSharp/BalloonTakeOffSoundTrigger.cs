using UnityEngine;

public class BalloonTakeOffSoundTrigger : MonoBehaviour
{
	public string balloonTakeOffSound;

	private bool m_IsEnable;

	private Rigidbody m_Balloon;

	private void Start()
	{
		if (!(SingletonMonoBehaviour<SoundManager>.singleton != null) && !(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) && SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			return;
		}
		FloatingBalloon floatingBalloon = Object.FindObjectOfType<FloatingBalloon>();
		if (floatingBalloon != null)
		{
			m_Balloon = floatingBalloon.GetComponent<Rigidbody>();
			if (m_Balloon != null)
			{
				m_IsEnable = true;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (m_IsEnable && other != null && other.name.StartsWith("Balloon") && balloonTakeOffSound != "")
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(balloonTakeOffSound, m_Balloon.transform, m_Balloon);
		}
	}
}
