using UnityEngine;

public class BoltEntityRenderer : MonoBehaviour
{
	public int rendererParentIndex;

	public GameObject rendererParentGo;

	public Vector3 oriLocalPos;

	public Quaternion oriLocalRotation;

	public Vector3 oriLocalScale;

	private void Update()
	{
		if (rendererParentGo == null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.boltEntityRendererParentDic.TryGetValue(rendererParentIndex, out rendererParentGo);
		}
		if (rendererParentGo != null)
		{
			base.transform.SetParent(rendererParentGo.transform, worldPositionStays: true);
			base.transform.localPosition = oriLocalPos;
			base.transform.localRotation = oriLocalRotation;
			base.transform.localScale = oriLocalScale;
		}
	}
}
