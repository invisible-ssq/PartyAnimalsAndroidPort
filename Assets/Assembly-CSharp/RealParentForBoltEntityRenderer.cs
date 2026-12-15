using UnityEngine;

public class RealParentForBoltEntityRenderer : MonoBehaviour
{
	public int index = 0;

	private void Awake()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.boltEntityRendererParentDic.Add(index, base.gameObject);
	}
}
