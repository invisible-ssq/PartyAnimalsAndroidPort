using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace AssetBundles;

public class AssetBundleDownloadFromWebOperation : AssetBundleAsyncLoadOperation
{
	private UnityWebRequest m_UnityWebRequest;

	private string m_Url;

	protected override bool asyncLoadIsDone => m_UnityWebRequest == null || m_UnityWebRequest.isDone;

	public AssetBundleDownloadFromWebOperation(string assetBundleName, UnityWebRequest unityWebRequest, FileStream fileStream)
		: base(assetBundleName, fileStream)
	{
		if (unityWebRequest == null)
		{
			throw new ArgumentNullException("unityWebRequest");
		}
		m_Url = unityWebRequest.url;
		m_UnityWebRequest = unityWebRequest;
		m_ReferencedCount = 1;
	}

	protected override void FinishLoad()
	{
		base.error = m_UnityWebRequest.error;
		if (!string.IsNullOrEmpty(base.error))
		{
			return;
		}
		if (AssetBundleManager.GetLoadedAssetBundle(base.assetBundleName, out var _) == null)
		{
			AssetBundle content = DownloadHandlerAssetBundle.GetContent(m_UnityWebRequest);
			if (content == null)
			{
				base.error = base.assetBundleName + " is not a valid asset bundle.";
			}
			else
			{
				base.loadedAssetBundle = new LoadedAssetBundle(content, m_FileStream);
				for (int i = 0; i < m_ReferencedCount - 1; i++)
				{
					base.loadedAssetBundle.IncreaseReferenceCount();
				}
			}
		}
		m_UnityWebRequest.Dispose();
		m_UnityWebRequest = null;
	}

	public override string GetSourceURI()
	{
		return m_Url;
	}
}
