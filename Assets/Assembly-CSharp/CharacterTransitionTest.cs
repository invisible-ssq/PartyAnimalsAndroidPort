using UnityEngine;

public class CharacterTransitionTest : MonoBehaviour
{
	public ParticleSystem particle;

	public float meshDisappearDelay = 0f;

	public float meshDisplayDelay = 3f;

	private float cd1;

	private float cd2;

	private bool isFading;

	private void HideMesh()
	{
		foreach (Transform item in base.transform)
		{
			if (item.GetComponent<SkinnedMeshRenderer>() != null)
			{
				Renderer component = item.gameObject.GetComponent<SkinnedMeshRenderer>();
				component.enabled = false;
			}
		}
	}

	private void DisplayMesh()
	{
		foreach (Transform item in base.transform)
		{
			if (item.GetComponent<SkinnedMeshRenderer>() != null)
			{
				Renderer component = item.gameObject.GetComponent<SkinnedMeshRenderer>();
				component.enabled = true;
			}
		}
	}

	private void Update()
	{
		if (!isFading && KMInput.GetKeyUp(KeyCode.E))
		{
			isFading = true;
			particle.Play();
			cd1 = meshDisappearDelay;
			cd2 = meshDisplayDelay;
		}
		if (isFading && cd1 >= 0f)
		{
			cd1 -= Time.deltaTime;
			if (cd1 < 0f)
			{
				HideMesh();
			}
		}
		if (isFading && cd2 >= 0f)
		{
			cd2 -= Time.deltaTime;
			if (cd2 < 0f)
			{
				DisplayMesh();
			}
		}
		if (cd2 <= 0f)
		{
			isFading = false;
		}
	}
}
