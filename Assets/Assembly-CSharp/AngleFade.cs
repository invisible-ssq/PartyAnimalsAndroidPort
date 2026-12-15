using UnityEngine;

public class AngleFade : MonoBehaviour
{
	public Material[] xPositiveMats;

	public Material[] xNegativeMats;

	public Material[] zPositiveMats;

	public Material[] zNegativeMats;

	public float fadeSpeed = 5f;

	private void Update()
	{
		Material[] array = xPositiveMats;
		foreach (Material material in array)
		{
			float value = Mathf.Max(Mathf.Clamp(base.transform.forward.x * fadeSpeed, -1f, 1f), 0f);
			material.SetFloat("_Cutoff", value);
		}
		Material[] array2 = xNegativeMats;
		foreach (Material material2 in array2)
		{
			float value2 = Mathf.Max(Mathf.Clamp((0f - base.transform.forward.x) * fadeSpeed, -1f, 1f), 0f);
			material2.SetFloat("_Cutoff", value2);
		}
		Material[] array3 = zPositiveMats;
		foreach (Material material3 in array3)
		{
			float value3 = Mathf.Max(Mathf.Clamp(base.transform.forward.z * fadeSpeed, -1f, 1f), 0f);
			material3.SetFloat("_Cutoff", value3);
		}
		Material[] array4 = zNegativeMats;
		foreach (Material material4 in array4)
		{
			float value4 = Mathf.Max(Mathf.Clamp((0f - base.transform.forward.z) * fadeSpeed, -1f, 1f), 0f);
			material4.SetFloat("_Cutoff", value4);
		}
	}
}
