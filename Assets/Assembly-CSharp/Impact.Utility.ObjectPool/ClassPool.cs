namespace Impact.Utility.ObjectPool;

public class ClassPool
{
	private IPoolable[] pooledObjects;

	private int lastAvailable;

	public void Initialize<T>(int poolSize) where T : class, IPoolable, new()
	{
		pooledObjects = new IPoolable[poolSize];
		for (int i = 0; i < pooledObjects.Length; i++)
		{
			pooledObjects[i] = new T();
		}
	}

	public bool TryGetObject<T>(out T obj) where T : class, IPoolable, new()
	{
		int num = 0;
		int num2 = lastAvailable;
		while (num < pooledObjects.Length)
		{
			IPoolable poolable = pooledObjects[num2];
			if (poolable.IsAvailable())
			{
				lastAvailable = num2;
				poolable.Retrieve();
				obj = poolable as T;
				return true;
			}
			num2++;
			num++;
			if (num2 >= pooledObjects.Length)
			{
				num2 = 0;
			}
		}
		obj = null;
		return false;
	}
}
