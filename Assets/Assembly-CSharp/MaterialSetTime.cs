using UnityEngine;

public class MaterialSetTime : MonoBehaviour
{
	private Material _material;

	public float timeScale = 1f;

	private void Start()
	{
		_material = GetComponent<Renderer>().sharedMaterial;
	}

	private void Update()
	{
		_material.SetFloat("_DeltaTime", Time.deltaTime * timeScale);
		_material.SetFloat("_CurrentTime", Time.time * timeScale);
		_material.SetFloat("_TimeScale", timeScale);
	}
}
