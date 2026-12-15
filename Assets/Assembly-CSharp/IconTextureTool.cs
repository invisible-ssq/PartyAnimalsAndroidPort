using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using UnityEngine;
using UnityEngine.UI;

public class IconTextureTool : AutoCreateSingleton<IconTextureTool>
{
	private Dictionary<Image, string> m_TextureDict = new Dictionary<Image, string>();

	public void ChangeTexture(Image image, string assetBundleName, string assetName)
	{
		if (!(image == null))
		{
			if (m_TextureDict.ContainsKey(image))
			{
				AssetBundleManager.UnloadAsset(m_TextureDict[image]);
			}
			if (!m_TextureDict.ContainsKey(image))
			{
				m_TextureDict.Add(image, assetBundleName);
			}
			Sprite sprite = AssetBundleManager.LoadAssetFromFile<Sprite>(assetBundleName, assetName);
			if (sprite != null)
			{
				image.sprite = sprite;
				return;
			}
			Debug.LogErrorFormat("[IconTextureTool] Load texture asset {0} in {1} error.", assetName, assetBundleName);
		}
	}

	public IEnumerator ChangeTextureAsync(Image image, string assetBundleName, string assetName)
	{
		if (image == null)
		{
			yield break;
		}
		if (m_TextureDict.ContainsKey(image))
		{
			AssetBundleManager.UnloadAsset(m_TextureDict[image]);
		}
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync(assetBundleName, assetName, typeof(Sprite));
		if (request != null)
		{
			if (!m_TextureDict.ContainsKey(image))
			{
				m_TextureDict.Add(image, assetBundleName);
			}
			yield return request;
			Sprite sprite = request.GetAsset<Sprite>();
			if (sprite != null)
			{
				image.sprite = sprite;
				yield break;
			}
			Debug.LogErrorFormat("[IconTextureTool] Load texture asset {0} in {1} error.", assetName, assetBundleName);
		}
	}

	public void ReleaseTexture(Image image)
	{
		if (!(image == null) && m_TextureDict.ContainsKey(image))
		{
			AssetBundleManager.UnloadAsset(m_TextureDict[image]);
			m_TextureDict.Remove(image);
		}
	}
}
