namespace Recreate.ObjectPool;

public class FreezingBulletPoolObject : ProjectilePoolObject, FreezingBullet.IOnEffectDisableCallback
{
	private FreezingBullet m_FreezingBullet;

	protected override void Awake()
	{
		base.Awake();
		m_FreezingBullet = GetComponent<FreezingBullet>();
		m_FreezingBullet.AddOnEffectDisableCallback(this);
	}

	public void OnEffectDisable()
	{
		if (!m_IsRecycled)
		{
			PoolManager.singleton.Recycle(category, base.gameObject);
		}
	}
}
