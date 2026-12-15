using UnityEngine;

public class TutorialGlass : MonoBehaviour
{
	public Rigidbody hammer;

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<TutorialLevelManager>.singleton != null && SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentTask == TutorialType.BreakGlass)
		{
			SingletonMonoBehaviour<TutorialLevelManager>.singleton.SetTask(TutorialType.PickUpWeapon);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.gameObject.layer == LayerMask.NameToLayer("Character"))
		{
			hammer.AddForce(base.transform.forward * 5000f);
		}
	}
}
