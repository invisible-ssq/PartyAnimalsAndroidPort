using UnityEngine;

public class FreezingBulletFXController : MonoBehaviour
{
	public ParticleSystem freezingBulletPartSys;

	public ParticleSystem freezingBulletExplodePartSys;

	public ParticleSystem freezingBulletFlakesPartSys;

	private void Start()
	{
		freezingBulletExplodePartSys.transform.parent = null;
	}

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.layer != 10)
		{
			freezingBulletPartSys.Play();
		}
	}

	public void FreezingBulletExplode(Vector3 pos)
	{
		freezingBulletExplodePartSys.transform.position = pos;
		freezingBulletExplodePartSys.Play();
	}

	public void StopFlakes()
	{
		freezingBulletFlakesPartSys.Stop();
	}

	public void PlayFlakes()
	{
		freezingBulletFlakesPartSys.Play();
	}

	private void OnDestroy()
	{
		if (freezingBulletPartSys != null && freezingBulletPartSys.gameObject != null)
		{
			Object.Destroy(freezingBulletPartSys.gameObject);
		}
		if (freezingBulletExplodePartSys != null && freezingBulletExplodePartSys.gameObject != null)
		{
			Object.Destroy(freezingBulletExplodePartSys.gameObject);
		}
		if (freezingBulletFlakesPartSys != null && freezingBulletFlakesPartSys.gameObject != null)
		{
			Object.Destroy(freezingBulletFlakesPartSys.gameObject);
		}
	}
}
