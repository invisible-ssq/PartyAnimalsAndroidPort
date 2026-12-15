using System.IO;
using UnityEngine;

namespace AssetBundles;

public abstract class AssetBundleAsyncLoadOperation : AssetBundleLoadOperation
{
	private bool m_Done;

	protected int m_ReferencedCount;

	protected FileStream m_FileStream;

	public string assetBundleName { get; private set; }

	public LoadedAssetBundle loadedAssetBundle { get; protected set; }

	public string error { get; protected set; }

	protected abstract bool asyncLoadIsDone { get; }

	protected abstract void FinishLoad();

	public override bool Update()
	{
		if (!m_Done && asyncLoadIsDone)
		{
			FinishLoad();
			m_Done = true;
		}
		return !m_Done;
	}

	public override bool IsDone()
	{
		return m_Done;
	}

	public abstract string GetSourceURI();

	protected AssetBundleAsyncLoadOperation(string assetBundleName, FileStream fileStream)
	{
		this.assetBundleName = assetBundleName;
		m_FileStream = fileStream;
	}

	public void IncreaseReferencedCount()
	{
		m_ReferencedCount++;
	}

	public int GetReferencedCount()
	{
		return m_ReferencedCount;
	}

	public virtual AssetBundle SyncAccessAssetBundle()
	{
		return null;
	}
}
