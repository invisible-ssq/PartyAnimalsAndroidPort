using UnityEngine;

public class BillboardFade : MonoBehaviour
{
	public Material billboardMat;

	private Vector3 orient = new Vector3(0f, 0f, -1f);

	private void Update()
	{
		float value = Mathf.Max(Mathf.Clamp((0f - base.transform.forward.z) * 5f, -1f, 1f), 0f);
		billboardMat.SetFloat("_Cutoff", value);
	}
}
