using System.Collections;
using AssetBundles;
using UnityEngine;

public class NewBehaviourScript123456 : MonoBehaviour
{
	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		AssetBundleLoadManifestOperation request = AssetBundleManager.Initialize();
		if (request != null)
		{
			yield return StartCoroutine(request);
		}
		yield return new WaitForSeconds(5f);
	}

	private void Update()
	{
	}
}
