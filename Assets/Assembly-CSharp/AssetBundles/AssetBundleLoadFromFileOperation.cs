using System;
using System.IO;
using UnityEngine;

namespace AssetBundles;

public class AssetBundleLoadFromFileOperation : AssetBundleAsyncLoadOperation
{
	private AssetBundleCreateRequest m_AssetBundleCreateRequest;

	private string m_Pathname;

	protected override bool asyncLoadIsDone => m_AssetBundleCreateRequest == null || m_AssetBundleCreateRequest.isDone;

	public AssetBundleLoadFromFileOperation(string assetBundleName, string pathname, AssetBundleCreateRequest assetBundleCreateRequest, FileStream fileStream)
		: base(assetBundleName, fileStream)
	{
		m_AssetBundleCreateRequest = assetBundleCreateRequest ?? throw new ArgumentNullException("assetBundleCreateRequest");
		m_Pathname = pathname;
		m_ReferencedCount = 1;
	}

	protected override void FinishLoad()
	{
		if (AssetBundleManager.GetLoadedAssetBundle(base.assetBundleName, out var _) != null)
		{
			return;
		}
		AssetBundle assetBundle = m_AssetBundleCreateRequest.assetBundle;
		if (assetBundle == null)
		{
			base.error = base.assetBundleName + " is not a valid asset bundle.";
			return;
		}
		base.loadedAssetBundle = new LoadedAssetBundle(m_AssetBundleCreateRequest.assetBundle, m_FileStream);
		for (int i = 0; i < m_ReferencedCount - 1; i++)
		{
			base.loadedAssetBundle.IncreaseReferenceCount();
		}
	}

	public override AssetBundle SyncAccessAssetBundle()
	{
		return m_AssetBundleCreateRequest?.assetBundle;
	}

	public override string GetSourceURI()
	{
		return m_Pathname;
	}
}
