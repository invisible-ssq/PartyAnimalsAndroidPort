using UnityEngine;

public class FreezingBulletEffect : MonoBehaviour
{
	public string explosionSoundId;

	private BaseSceneConfig config;

	public Transform myTransform;

	public Renderer renderer;

	public FreezingBulletFXController freezingBulletFxController;

	private Rigidbody m_Rigidbody;

	private Vector3 _lastPos;

	private void Start()
	{
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (config == null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null)
		{
			config = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig;
		}
		if (config != null)
		{
			Vector3 position = myTransform.position;
			float num = Vector3.Distance(position, config.recycleWeaponPosition);
			float num2 = Vector3.Distance(_lastPos, config.recycleWeaponPosition);
			if (num < 0.1f && num2 > 0.1f)
			{
				PlayDisappearEffect(_lastPos);
				PlayExplosionSound(_lastPos);
			}
			else if (num > 0.1f && num2 < 0.1f)
			{
				PlayAppearEffect(position);
			}
			_lastPos = position;
		}
	}

	private void PlayExplosionSound(Vector3 pos)
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(explosionSoundId, pos);
		}
	}

	private void PlayDisappearEffect(Vector3 pos)
	{
		renderer.enabled = false;
		freezingBulletFxController.FreezingBulletExplode(pos);
		freezingBulletFxController.StopFlakes();
	}

	private void PlayAppearEffect(Vector3 pos)
	{
		renderer.enabled = true;
		freezingBulletFxController.PlayFlakes();
	}
}
