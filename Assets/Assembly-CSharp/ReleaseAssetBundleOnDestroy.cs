using AssetBundles;
using UnityEngine;

public class ReleaseAssetBundleOnDestroy : MonoBehaviour
{
	private string m_AssetBundleName;

	private int m_InstanceId;

	public void Initialize(string assetBundleName)
	{
		m_InstanceId = GetInstanceID();
		m_AssetBundleName = assetBundleName;
	}

	private void OnDestroy()
	{
		if (m_InstanceId == GetInstanceID())
		{
			AssetBundleManager.UnloadAsset(m_AssetBundleName);
		}
	}
}
