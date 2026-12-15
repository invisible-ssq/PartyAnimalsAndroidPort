using UnityEngine;

public class ColorMaskAlpha : MonoBehaviour
{
	public Transform colorMaskAlpha;

	private void OnTransformChildrenChanged()
	{
		colorMaskAlpha.SetAsLastSibling();
	}
}
