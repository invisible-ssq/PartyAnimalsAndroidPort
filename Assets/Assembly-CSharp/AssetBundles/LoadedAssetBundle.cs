using System.IO;
using UnityEngine;

namespace AssetBundles;

public class LoadedAssetBundle
{
	public readonly AssetBundle m_AssetBundle;

	public float m_DeleteTime;

	private int m_ReferencedCount;

	private FileStream m_FileStream;

	private bool m_ReferencedCountDecreaseDelay;

	public void OnUnload()
	{
		m_AssetBundle.Unload(unloadAllLoadedObjects: false);
		if (m_FileStream != null)
		{
			m_FileStream.Close();
		}
	}

	public LoadedAssetBundle(AssetBundle assetBundle, FileStream fileStream)
	{
		m_AssetBundle = assetBundle;
		m_FileStream = fileStream;
		m_ReferencedCount = 1;
	}

	public void IncreaseReferenceCount()
	{
		if (m_ReferencedCountDecreaseDelay)
		{
			m_ReferencedCountDecreaseDelay = false;
		}
		else
		{
			m_ReferencedCount++;
		}
	}

	public void DecreaseReferenceCount()
	{
		m_ReferencedCount--;
	}

	public bool IsReadyToUnload()
	{
		return m_ReferencedCount <= 0;
	}

	public void SetDecreaseDelay()
	{
		m_ReferencedCountDecreaseDelay = true;
	}
}
