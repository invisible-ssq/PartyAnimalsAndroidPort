using System.Collections.Generic;
using UnityEngine;

namespace SystemConfig;

[CreateAssetMenu(fileName = "GraphicsCardMarks", menuName = "GraphicsConfig/GraphicsCardMarks", order = 101)]
public class GraphicsCardMarks : ScriptableObject
{
	public List<GraphicsVendor> vendors;

	public int lowMark;

	public int mediumMark;

	public const string kEmptyIdentifier = "None";

	public QualityLevel GetLevelOfDevice(string deviceName)
	{
		if (string.IsNullOrEmpty(deviceName) || vendors == null)
		{
			return QualityLevel.Medium;
		}
		GraphicsVendor graphicsVendor = null;
		for (int i = 0; i < vendors.Count; i++)
		{
			GraphicsVendor graphicsVendor2 = vendors[i];
			if (deviceName.Contains(graphicsVendor2.vendor))
			{
				graphicsVendor = graphicsVendor2;
				break;
			}
		}
		if (graphicsVendor == null)
		{
			return QualityLevel.Medium;
		}
		GraphicsProduct graphicsProduct = null;
		GraphicsProduct graphicsProduct2 = null;
		foreach (GraphicsProduct product in graphicsVendor.products)
		{
			if (product.product == "None")
			{
				graphicsProduct2 = product;
			}
			else if (deviceName.Contains(product.product))
			{
				graphicsProduct = product;
				break;
			}
		}
		if (graphicsProduct == null)
		{
			if (graphicsProduct2 == null)
			{
				return QualityLevel.Medium;
			}
			graphicsProduct = graphicsProduct2;
		}
		GraphicsNiche graphicsNiche = null;
		GraphicsNiche graphicsNiche2 = null;
		foreach (GraphicsNiche nich in graphicsProduct.niches)
		{
			if (nich.niche == "None")
			{
				graphicsNiche2 = nich;
			}
			else if (deviceName.Contains(nich.niche))
			{
				graphicsNiche = nich;
				break;
			}
		}
		if (graphicsNiche == null)
		{
			if (graphicsNiche2 == null)
			{
				return QualityLevel.Medium;
			}
			graphicsNiche = graphicsNiche2;
		}
		GraphicsDeviceInfo graphicsDeviceInfo = null;
		GraphicsDeviceInfo graphicsDeviceInfo2 = null;
		foreach (GraphicsDeviceInfo deviceInfo in graphicsNiche.deviceInfos)
		{
			if (deviceInfo.model == "None")
			{
				graphicsDeviceInfo2 = deviceInfo;
			}
			else if (deviceName.Contains(deviceInfo.model))
			{
				graphicsDeviceInfo = deviceInfo;
				break;
			}
		}
		if (graphicsDeviceInfo == null && graphicsDeviceInfo2 != null)
		{
			graphicsDeviceInfo = graphicsDeviceInfo2;
		}
		if (graphicsDeviceInfo == null)
		{
			return QualityLevel.Medium;
		}
		int mark = graphicsDeviceInfo.mark;
		return (mark < lowMark) ? QualityLevel.Low : ((mark < mediumMark) ? QualityLevel.Medium : QualityLevel.High);
	}
}
