using UnityEngine;

public class TutorialArenaDetector : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == LayerMask.NameToLayer("Character") && !other.transform.parent.name.Contains("Ai"))
		{
			SingletonMonoBehaviour<TutorialLevelManager>.singleton.HideTutorialTip();
			SingletonMonoBehaviour<TutorialSoundInterface>.singleton.HideSubtitle();
			Object.Destroy(this);
		}
	}
}
