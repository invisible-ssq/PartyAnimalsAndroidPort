using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio2;

[CreateAssetMenu(fileName = "XFur Studio - Fur Strands Asset", menuName = "XFur Studio 2/New Fur Strands Asset")]
public class XFurStudioStrandsAsset : ScriptableObject
{
	[Serializable]
	public class XFurStrandShape
	{
		public Texture2D customShape;

		public float horizontalSize = 1f;

		public float verticalSize = 1f;

		public float gradient = 0.5f;

		public void GenerateStrandShape(Texture2D shapeTex)
		{
			for (int i = 0; i < shapeTex.width; i++)
			{
				for (int j = 0; j < shapeTex.width; j++)
				{
					float num = Vector2.Distance(new Vector2((int)((float)shapeTex.width * 0.5f), (int)((float)shapeTex.width * 0.5f)), new Vector2(j, i));
					float num2 = Mathf.Pow(Mathf.Clamp01(1f - num / ((float)shapeTex.width * 0.5f)), 0.5f + 2.5f * gradient);
					shapeTex.SetPixel(j, i, new Color(num2, num2, num2, 1f));
				}
			}
			shapeTex.Apply();
			Texture2D texture2D = new Texture2D((int)((float)shapeTex.width * horizontalSize), (int)((float)shapeTex.height * verticalSize));
			Color[] array = new Color[texture2D.width * texture2D.height];
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = Color.black;
			}
			texture2D.SetPixels(array);
			texture2D.Apply();
			for (int l = 0; l < shapeTex.width; l++)
			{
				for (int m = 0; m < shapeTex.width; m++)
				{
					Color pixel = shapeTex.GetPixel(m, l);
					Color pixel2 = texture2D.GetPixel((int)Mathf.Clamp((float)m * horizontalSize, 0f, texture2D.width), (int)Mathf.Clamp((float)l * verticalSize, 0f, texture2D.height));
					texture2D.SetPixel(color: (!(pixel2 != Color.black)) ? pixel : Color.Lerp(pixel, pixel2, 0.5f), x: (int)Mathf.Clamp((float)m * horizontalSize, 0f, texture2D.width), y: (int)Mathf.Clamp((float)l * verticalSize, 0f, texture2D.height));
				}
			}
			texture2D.Apply();
			int num3 = (shapeTex.width - texture2D.width) / 2;
			int num4 = (shapeTex.height - texture2D.height) / 2;
			for (int n = 0; n < shapeTex.width; n++)
			{
				for (int num5 = 0; num5 < shapeTex.width; num5++)
				{
					if (num5 > num3 && num5 < shapeTex.width - num3)
					{
						if (n > num4 && n < shapeTex.height - num4)
						{
							shapeTex.SetPixel(num5, n, texture2D.GetPixel(Mathf.Clamp(num5 - num3, 0, texture2D.width), Mathf.Clamp(n - num4, 0, texture2D.height)));
						}
						else
						{
							shapeTex.SetPixel(num5, n, Color.black);
						}
					}
					else
					{
						shapeTex.SetPixel(num5, n, Color.black);
					}
				}
			}
			shapeTex.Apply();
			UnityEngine.Object.DestroyImmediate(texture2D);
		}
	}

	public enum XFurStrandsMethod
	{
		ProcedurallyGenerated,
		CustomTexture
	}

	public XFurStrandsMethod xfurStrandsMethod;

	public Texture2D CustomStrandsTexture;

	[SerializeField]
	protected Texture2D proceduralStrandsTexture;

	public XFurStrandShape strandShapeA = new XFurStrandShape();

	public XFurStrandShape strandShapeB = new XFurStrandShape();

	public float firstPassDensity = 0.85f;

	public float secondPassDensity = 0.5f;

	public float firstPassSize = 0.25f;

	public float secondPassSize = 0.35f;

	public float firstPassVariation = 1f;

	public float secondPassVariation = 1f;

	public bool randomizeRotations = false;

	public bool generateMips = true;

	public float roundness = 1f;

	public float horizontalAspect = 1f;

	public float verticalAspect = 1f;

	public float gradientStrength = 0.5f;

	public float strandsDensity = 0.5f;

	public string Version => "2.1.0";

	public Texture2D FurStrands => xfurStrandsMethod switch
	{
		XFurStrandsMethod.ProcedurallyGenerated => proceduralStrandsTexture ? proceduralStrandsTexture : Texture2D.blackTexture, 
		XFurStrandsMethod.CustomTexture => CustomStrandsTexture ? CustomStrandsTexture : Texture2D.blackTexture, 
		_ => proceduralStrandsTexture, 
	};

	private List<Vector2> GeneratePoissonPoints(float radius)
	{
		List<Vector2> list = new List<Vector2>();
		List<Vector2> list2 = new List<Vector2>();
		float num = radius / Mathf.Sqrt(2f);
		int[,] array = new int[Mathf.CeilToInt(512f / num), Mathf.CeilToInt(512f / num)];
		list2.Add(new Vector2(256f, 256f));
		while (list2.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			Vector2 vector = list2[index];
			bool flag = false;
			for (int i = 0; i < 30; i++)
			{
				float f = UnityEngine.Random.value * (float)Math.PI * 2f;
				Vector2 vector2 = new Vector2(Mathf.Sin(f), Mathf.Cos(f));
				Vector2 vector3 = vector + vector2 * UnityEngine.Random.Range(radius, 2f * radius);
				if (IsValidPoissonPoint(vector3, radius, num, list, array))
				{
					list.Add(vector3);
					list2.Add(vector3);
					array[(int)(vector3.x / num), (int)(vector3.y / num)] = list.Count;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.RemoveAt(index);
			}
		}
		return list;
	}

	private int LoopValue(int value, int limit)
	{
		if (value >= limit)
		{
			return value - limit;
		}
		if (value < 0)
		{
			return limit + value;
		}
		return value;
	}

	public void PoissonStrandsGenerator()
	{
		if (!proceduralStrandsTexture)
		{
			proceduralStrandsTexture = new Texture2D(512, 512, TextureFormat.RGBA32, generateMips);
			proceduralStrandsTexture.name = "Fur Strands Output";
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(proceduralStrandsTexture, allowDestroyingAssets: true);
			proceduralStrandsTexture = new Texture2D(512, 512, TextureFormat.RGBA32, generateMips);
			proceduralStrandsTexture.name = "Fur Strands Output";
		}
		Color[] array = new Color[262144];
		for (int i = 0; i < 262144; i++)
		{
			array[i] = Color.black;
		}
		proceduralStrandsTexture.SetPixels(array);
		proceduralStrandsTexture.Apply();
		float gradient = strandShapeA.gradient;
		float gradient2 = strandShapeB.gradient;
		float radius = Mathf.Lerp(512f, 16f, firstPassDensity);
		List<Vector2> list = GeneratePoissonPoints(radius);
		foreach (Vector2 item in list)
		{
			int num = Mathf.Clamp((int)(UnityEngine.Random.Range(84f * firstPassVariation, 84f) * firstPassSize), 16, 84);
			Texture2D texture2D = new Texture2D(num, num, TextureFormat.RGBA32, mipChain: false);
			strandShapeA.gradient = Mathf.Clamp01(UnityEngine.Random.Range(gradient * (1f - 0.35f * firstPassVariation), gradient * (1f + 0.35f * firstPassVariation)));
			strandShapeA.GenerateStrandShape(texture2D);
			int num2 = LoopValue(Mathf.RoundToInt(item.x - (float)(num / 2)), 512);
			int num3 = LoopValue(Mathf.RoundToInt(item.y - (float)(num / 2)), 512);
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					int x = LoopValue(num2 + k, 512);
					int y = LoopValue(num3 + j, 512);
					Color color = new Color(Mathf.Lerp(texture2D.GetPixel(k, j).r, proceduralStrandsTexture.GetPixel(x, y).r, 1f - texture2D.GetPixel(k, j).r), 0f, 0f, 1f);
					proceduralStrandsTexture.SetPixel(x, y, color);
				}
			}
			UnityEngine.Object.DestroyImmediate(texture2D);
		}
		radius = Mathf.Lerp(512f, 16f, secondPassDensity);
		list = GeneratePoissonPoints(radius);
		foreach (Vector2 item2 in list)
		{
			int num4 = Mathf.Clamp((int)(UnityEngine.Random.Range(84f * secondPassVariation, 84f) * secondPassSize), 16, 84);
			Texture2D texture2D2 = new Texture2D(num4, num4, TextureFormat.RGBA32, mipChain: false);
			strandShapeB.gradient = Mathf.Clamp01(UnityEngine.Random.Range(gradient2 * (1f - 0.35f * secondPassVariation), gradient2 * (1f + 0.35f * secondPassVariation)));
			strandShapeB.GenerateStrandShape(texture2D2);
			int num5 = LoopValue(Mathf.RoundToInt(item2.x - (float)(num4 / 2)), 512);
			int num6 = LoopValue(Mathf.RoundToInt(item2.y - (float)(num4 / 2)), 512);
			for (int l = 0; l < num4; l++)
			{
				for (int m = 0; m < num4; m++)
				{
					int x2 = LoopValue(num5 + m, 512);
					int y2 = LoopValue(num6 + l, 512);
					Color color2 = new Color(proceduralStrandsTexture.GetPixel(x2, y2).r, Mathf.Lerp(texture2D2.GetPixel(m, l).r, proceduralStrandsTexture.GetPixel(x2, y2).g, 1f - texture2D2.GetPixel(m, l).r), 0f, 1f);
					proceduralStrandsTexture.SetPixel(x2, y2, color2);
				}
			}
			UnityEngine.Object.DestroyImmediate(texture2D2);
		}
		proceduralStrandsTexture.Apply();
		proceduralStrandsTexture.wrapMode = TextureWrapMode.Repeat;
		proceduralStrandsTexture.anisoLevel = 16;
	}

	private bool IsValidPoissonPoint(Vector2 point, float radius, float cellSize, List<Vector2> points, int[,] grid)
	{
		if (point.x >= 0f && point.x < 512f && point.y >= 0f && point.y < 512f)
		{
			int num = (int)(point.x / cellSize);
			int num2 = (int)(point.y / cellSize);
			int num3 = Mathf.Max(0, num - 2);
			int num4 = Mathf.Min(num + 2, grid.GetLength(0) - 1);
			int num5 = Mathf.Max(0, num2 - 2);
			int num6 = Mathf.Min(num2 + 2, grid.GetLength(1) - 1);
			for (int i = num3; i <= num4; i++)
			{
				for (int j = num5; j <= num6; j++)
				{
					int num7 = grid[i, j] - 1;
					if (num7 != -1)
					{
						float sqrMagnitude = (point - points[num7]).sqrMagnitude;
						if (sqrMagnitude < radius * radius)
						{
							return false;
						}
					}
				}
			}
			return true;
		}
		return false;
	}
}
