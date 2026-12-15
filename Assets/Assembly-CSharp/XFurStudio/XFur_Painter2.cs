using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio;

public class XFur_Painter2 : MonoBehaviour
{
	[Serializable]
	public struct XFurPainter_PainterData
	{
		public List<Texture2D> undoSpaces;

		public Texture2D painterTex;

		public Texture2D furData0;

		public Texture2D furData1;

		public Texture2D originalFDat0;

		public Texture2D originalFDat1;

		public Material originalMat;
	}

	private float distance = 1f;

	[Range(256f, 2048f)]
	public int textureSize = 512;

	public bool startWithFullFur;

	public KeyCode movePivotKey = KeyCode.Mouse2;

	public KeyCode rotationKey = KeyCode.Mouse2;

	private float orbitX;

	private float orbitY;

	private Vector3 origin;

	private XFurPainter_PainterData[] perMaterialData;

	[HideInInspector]
	public GUISkin customSkin;

	[HideInInspector]
	public Texture2D icon0N;

	[HideInInspector]
	public Texture2D icon0A;

	[HideInInspector]
	public Texture2D icon1N;

	[HideInInspector]
	public Texture2D icon1A;

	[HideInInspector]
	public Texture2D icon2N;

	[HideInInspector]
	public Texture2D icon2A;

	[HideInInspector]
	public Texture2D icon3N;

	[HideInInspector]
	public Texture2D icon3A;

	[HideInInspector]
	public Texture2D icon4N;

	[HideInInspector]
	public Texture2D icon4A;

	[HideInInspector]
	public Texture2D icon5N;

	[HideInInspector]
	public Texture2D icon5A;

	[HideInInspector]
	public Texture2D icon6N;

	[HideInInspector]
	public Texture2D icon6A;

	[HideInInspector]
	public Texture2D icon7N;

	[HideInInspector]
	public Texture2D icon7A;

	[HideInInspector]
	public Texture2D icon8N;

	[HideInInspector]
	public Texture2D icon8A;

	private XFur_System target;

	private int brushSize = 16;

	private float brushStrength = 5f;

	private int tool = 0;

	private string toolTip;

	private bool isPainting;

	private float tStep;

	private bool ready;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1f);
		target = UnityEngine.Object.FindObjectOfType<XFur_System>();
		if ((bool)target)
		{
			base.transform.forward = -target.transform.root.forward;
			orbitX = base.transform.eulerAngles.y;
			origin = target.transform.position;
			distance = target.GetComponent<Renderer>().bounds.extents.magnitude + 1f;
			if (!target.GetComponent<MeshCollider>())
			{
				Mesh tMesh = new Mesh();
				if ((bool)target.GetComponent<SkinnedMeshRenderer>())
				{
					target.GetComponent<SkinnedMeshRenderer>().BakeMesh(tMesh);
				}
				target.gameObject.AddComponent<MeshCollider>();
				target.GetComponent<MeshCollider>().sharedMesh = (target.GetComponent<SkinnedMeshRenderer>() ? tMesh : target.Mesh);
			}
			perMaterialData = new XFurPainter_PainterData[target.materialProfiles.Length];
			for (int i = 0; i < perMaterialData.Length; i++)
			{
				if (target.materialProfiles[i].furmatType == 2)
				{
					PrepareMaterial(i);
				}
			}
		}
		ready = true;
	}

	private void PrepareMaterial(int index)
	{
		int furMaterials = target.FurMaterials;
		furMaterials = 0;
		Texture2D texture2D = null;
		Texture2D texture2D2 = null;
		perMaterialData[index].undoSpaces = new List<Texture2D>();
		if (furMaterials > 1 || target.materialProfiles[index].furmatReadBaseFur == 0)
		{
			texture2D = (Texture2D)target.materialProfiles[index].originalMat.GetTexture("_FurData0");
			texture2D2 = (Texture2D)target.materialProfiles[index].originalMat.GetTexture("_FurData1");
			perMaterialData[index].originalFDat0 = texture2D;
			perMaterialData[index].originalFDat1 = texture2D2;
			perMaterialData[index].originalMat = target.materialProfiles[index].originalMat;
		}
		else
		{
			texture2D = target.materialProfiles[index].furmatData0;
			texture2D2 = target.materialProfiles[index].furmatData1;
			perMaterialData[index].originalMat = target.GetComponent<Renderer>().sharedMaterials[index];
		}
		perMaterialData[index].painterTex = new Texture2D(256, 256);
		perMaterialData[index].painterTex.SetPixels(new Color[65536]);
		perMaterialData[index].painterTex.Apply();
		if ((bool)texture2D)
		{
			textureSize = texture2D.width;
			perMaterialData[index].furData0 = new Texture2D(texture2D.width, texture2D.height, TextureFormat.ARGB32, mipChain: true, linear: true);
			perMaterialData[index].furData0.SetPixels(texture2D.GetPixels());
			perMaterialData[index].furData0.Apply();
		}
		if ((bool)texture2D2)
		{
			textureSize = texture2D2.width;
			perMaterialData[index].furData1 = new Texture2D(texture2D2.width, texture2D2.height, TextureFormat.ARGB32, mipChain: true, linear: true);
			perMaterialData[index].furData1.SetPixels(texture2D2.GetPixels());
			perMaterialData[index].furData1.Apply();
		}
		Color[] array = new Color[textureSize * textureSize];
		Color[] array2 = new Color[textureSize * textureSize];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Color(startWithFullFur ? 1 : 0, 1f, 1f, 1f);
			array2[i] = new Color(0.5f, 0.5f, 0.5f, 1f);
		}
		if (!texture2D)
		{
			perMaterialData[index].furData0 = new Texture2D(textureSize, textureSize, TextureFormat.ARGB32, mipChain: true, linear: true);
			perMaterialData[index].furData0.SetPixels(array);
			perMaterialData[index].furData0.Apply();
		}
		if (!texture2D2)
		{
			perMaterialData[index].furData1 = new Texture2D(textureSize, textureSize, TextureFormat.ARGB32, mipChain: true, linear: true);
			perMaterialData[index].furData1.SetPixels(array2);
			perMaterialData[index].furData1.Apply();
		}
		if (furMaterials > 1 || target.materialProfiles[index].furmatReadBaseFur == 0)
		{
			target.materialProfiles[index].furmatData0 = perMaterialData[index].furData0;
			target.materialProfiles[index].furmatData1 = perMaterialData[index].furData1;
			target.materialProfiles[index].originalMat.SetTexture("_FurData0", perMaterialData[index].furData0);
			target.materialProfiles[index].originalMat.SetTexture("_FurData1", perMaterialData[index].furData1);
			target.GetComponent<Renderer>().sharedMaterials[index].SetTexture("_FurPainter", perMaterialData[index].painterTex);
		}
		else
		{
			target.GetComponent<Renderer>().sharedMaterials[index].SetTexture("_FurPainter", perMaterialData[index].painterTex);
			target.materialProfiles[index].furmatData0 = perMaterialData[index].furData0;
			target.materialProfiles[index].furmatData1 = perMaterialData[index].furData1;
		}
		perMaterialData[index].undoSpaces.Add(new Texture2D(textureSize, textureSize));
		perMaterialData[index].undoSpaces[0] = UnityEngine.Object.Instantiate(perMaterialData[index].furData0);
	}

	private void OnGUI()
	{
		float num = (float)Screen.height / 600f;
		GUIStyle gUIStyle = new GUIStyle();
		GUIStyle gUIStyle2 = new GUIStyle();
		GUIStyle style = new GUIStyle();
		gUIStyle.normal.textColor = Color.white;
		gUIStyle.fontSize = (int)(9f * num);
		gUIStyle.fontStyle = FontStyle.Italic;
		gUIStyle2.normal.textColor = Color.white;
		gUIStyle2.fontSize = (int)(14f * num);
		gUIStyle2.fontStyle = FontStyle.Bold;
		GUI.skin = customSkin;
		GUILayout.BeginArea(new Rect(0f, (float)Screen.height - 32f * num, Screen.width, 32f * num));
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Label("XFur Painter™ 2.0. Copyright© 2018, Jorge Pinal Negrete", gUIStyle);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		gUIStyle.fontSize = (int)(14f * num);
		GUILayout.BeginArea(new Rect(32f * num, 50f * num, 200f * num, 30f * num));
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Label("Fur Appearance Tools", gUIStyle2);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		GUILayout.BeginArea(new Rect(32f * num, 128f * num, 200f * num, 30f * num));
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Label("Fur Grooming Tools", gUIStyle2);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		GUILayout.BeginArea(new Rect(32f * num, 210f * num, 300f * num, 90f * num));
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Label("Brush Settings", gUIStyle2);
		GUILayout.Space(100f);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
		gUIStyle2.fontSize = (int)(12f * num);
		GUILayout.BeginHorizontal();
		GUILayout.Label("Brush Size", gUIStyle2, GUILayout.Width(90f * num));
		GUILayout.Space(12f);
		brushSize = (int)GUILayout.HorizontalSlider(brushSize, textureSize / 256, 32 * textureSize / 256, GUILayout.Width(100f * num), GUILayout.MaxHeight(16f * num));
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Brush Strength", gUIStyle2, GUILayout.Width(90f * num));
		GUILayout.Space(12f);
		brushStrength = GUILayout.HorizontalSlider(brushStrength, 1f, 8f, GUILayout.Width(100f * num), GUILayout.MaxHeight(16f * num));
		GUILayout.EndHorizontal();
		gUIStyle2.fontSize = (int)(14f * num);
		GUILayout.EndArea();
		GUI.BeginGroup(new Rect(32f * num, 32f * num, 200f * num, 280f * num));
		if (GUI.Button(new Rect(8f * num, 40f * num, 40f * num, 40f * num), (tool == 0) ? icon0A : icon0N, style))
		{
			tool = 0;
		}
		if (GUI.Button(new Rect(56f * num, 40f * num, 40f * num, 40f * num), (tool == 1) ? icon1A : icon1N, style))
		{
			tool = 1;
		}
		if (GUI.Button(new Rect(104f * num, 40f * num, 40f * num, 40f * num), (tool == 2) ? icon3A : icon3N, style))
		{
			tool = 2;
		}
		if (GUI.Button(new Rect(152f * num, 40f * num, 40f * num, 40f * num), (tool == 3) ? icon2A : icon2N, style))
		{
			tool = 3;
		}
		if (GUI.Button(new Rect(8f * num, 118f * num, 40f * num, 40f * num), (tool == 4) ? icon4A : icon4N, style))
		{
			tool = 4;
		}
		if (GUI.Button(new Rect(56f * num, 118f * num, 40f * num, 40f * num), (tool == 5) ? icon5A : icon5N, style))
		{
			tool = 5;
		}
		GUI.EndGroup();
		switch (tool)
		{
		default:
			toolTip = "";
			break;
		case 0:
			toolTip = "Use the numeric keys 1-6 to select a tool\nLeft Shift+Mouse Wheel = Brush Size\nLeft Control+Mouse Wheel = Brush Strength\n\nSelected Tool : 1. Shaving Tool.\nLeft Click = Add Fur\nRight Click = Shave Fur";
			break;
		case 1:
			toolTip = "Use the numeric keys 1-6 to select a tool\nLeft Shift+Mouse Wheel = Brush Size\nLeft Control+Mouse Wheel = Brush Strength\n\nSelected Tool : 2. Trimming Tool.\nLeft Click = Longer Fur\nRight Click = Shorter Fur";
			break;
		case 2:
			toolTip = "Use the numeric keys 1-6 to select a tool\nLeft Shift+Mouse Wheel = Brush Size\nLeft Control+Mouse Wheel = Brush Strength\n\nSelected Tool : 4. Shadowing Tool.\nLeft Click = Darken Fur\nRight Click = Bright Fur";
			break;
		case 3:
			toolTip = "Use the numeric keys 1-6 to select a tool\nLeft Shift+Mouse Wheel = Brush Size\nLeft Control+Mouse Wheel = Brush Strength\n\nSelected Tool : 3. Thinning tool.\nLeft Click = Thinner Fur\nRight Click = Thicker Fur";
			break;
		case 4:
			toolTip = "Use the numeric keys 1-6 to select a tool\nLeft Shift+Mouse Wheel = Brush Size\nLeft Control+Mouse Wheel = Brush Strength\n\nSelected Tool : 5. Grooming Tool.\nLeft Click+Drag to groom the fur\nRight Click to remove any grooming";
			break;
		case 5:
			toolTip = "Use the numeric keys 1-6 to select a tool\nLeft Shift+Mouse Wheel = Brush Size\nLeft Control+Mouse Wheel = Brush Strength\n\nSelected Tool : 6. Fur Fixer.\nLeft Click = Add Fur Stiffness\nRight Click = Reduce Fur Stiffness";
			break;
		}
		GUI.BeginGroup(new Rect(32f * num, (float)Screen.height - 130f * num, 256f * num, 110f * num));
		GUI.TextArea(new Rect(0f, 0f, 256f * num, 110f * num), toolTip, gUIStyle);
		GUI.EndGroup();
	}

	private void LateUpdate()
	{
		if (ready)
		{
			MouseOrbit();
			PaintMesh();
			target.XFur_UpdateFurMaterials();
		}
	}

	private void PaintMesh()
	{
		if ((bool)target)
		{
			Material[] sharedMaterials = target.GetComponent<Renderer>().sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				material.EnableKeyword("XFUR_PAINTER");
			}
		}
		int num = 0;
		if (target.materialProfiles[target.materialProfileIndex].furmatForceUV2Grooming == 1)
		{
			num = ((tool >= 4) ? 1 : 0);
			target.GetComponent<Renderer>().sharedMaterials[target.materialProfileIndex].SetFloat("_UV2Painting", num);
		}
		if (Input.GetKeyDown("1"))
		{
			tool = 0;
		}
		if (Input.GetKeyDown("2"))
		{
			tool = 1;
		}
		if (Input.GetKeyDown("3"))
		{
			tool = 2;
		}
		if (Input.GetKeyDown("4"))
		{
			tool = 3;
		}
		if (Input.GetKeyDown("5"))
		{
			tool = 4;
		}
		if (Input.GetKeyDown("6"))
		{
			tool = 5;
		}
		if (Input.GetKey(KeyCode.LeftShift))
		{
			brushSize = (int)Mathf.Clamp((float)brushSize + Input.GetAxis("Mouse ScrollWheel") * 32f, textureSize / 256, 32 * textureSize / 256);
		}
		if (Input.GetKey(KeyCode.LeftControl))
		{
			brushStrength = Mathf.Clamp(brushStrength + Input.GetAxis("Mouse ScrollWheel") * 12f, 1f, 8f);
		}
		if (Input.GetMouseButton(0))
		{
			isPainting = true;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, 16f))
			{
				Vector2 vector = ((num == 0) ? hitInfo.textureCoord : hitInfo.textureCoord2) * textureSize;
				if (tool < 4)
				{
					Color[] array = new Color[brushSize * brushSize];
					Color[] pixels = perMaterialData[target.materialProfileIndex].furData0.GetPixels((int)Mathf.Clamp(vector.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize);
					int num2 = 0;
					int num3 = 0;
					for (int j = 0; j < array.Length; j++)
					{
						num2++;
						if (num2 >= brushSize)
						{
							num3++;
							num2 = 0;
						}
						float num4 = Vector2.Distance(new Vector2(num2, num3), new Vector2((float)brushSize * 0.5f, (float)brushSize * 0.5f));
						float num5 = ((num4 > (float)brushSize * 0.5f) ? 0f : (1f - num4 / ((float)brushSize * 0.5f)));
						switch (tool)
						{
						case 0:
							array[j] = Vector4.Min(pixels[j] + new Color(1f * num5, 0f, 0f, 0f), Vector4.one);
							break;
						case 1:
							array[j] = Vector4.Min(pixels[j] + new Color(0f, num5 * brushStrength * Time.deltaTime * brushStrength, 0f, 0f), Vector4.one);
							break;
						case 2:
							array[j] = Vector4.Min(pixels[j] + new Color(0f, 0f, num5 * brushStrength * Time.deltaTime * brushStrength, 0f), Vector4.one);
							break;
						case 3:
							array[j] = Vector4.Min(pixels[j] + new Color(0f, 0f, 0f, num5 * brushStrength * Time.deltaTime * brushStrength), Vector4.one);
							break;
						}
					}
					perMaterialData[target.materialProfileIndex].furData0.SetPixels((int)Mathf.Clamp(vector.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize, array);
					perMaterialData[target.materialProfileIndex].furData0.Apply();
				}
				else
				{
					Color[] array2 = new Color[brushSize * brushSize];
					Color[] pixels2 = perMaterialData[target.materialProfileIndex].furData1.GetPixels((int)Mathf.Clamp(vector.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize);
					int num6 = 0;
					int num7 = 0;
					SkinnedMeshRenderer component = target.GetComponent<SkinnedMeshRenderer>();
					Vector3 up = base.transform.up;
					Vector3 right = base.transform.right;
					Vector3 rhs = ((!component) ? target.transform.forward : target.GetComponent<SkinnedMeshRenderer>().rootBone.forward);
					Vector3 rhs2 = ((!component) ? target.transform.up : target.GetComponent<SkinnedMeshRenderer>().rootBone.up);
					Vector3 rhs3 = ((!component) ? target.transform.right : target.GetComponent<SkinnedMeshRenderer>().rootBone.right);
					float num8 = Vector3.Dot(up, rhs3) * Input.GetAxis("Mouse Y") * Time.deltaTime * 3f * brushStrength + Vector3.Dot(right, rhs3) * Input.GetAxis("Mouse X") * Time.deltaTime * 3f * brushStrength;
					float num9 = Vector3.Dot(up, rhs2) * Input.GetAxis("Mouse Y") * Time.deltaTime * 3f * brushStrength;
					float num10 = Vector3.Dot(right, rhs) * Input.GetAxis("Mouse X") * Time.deltaTime * 3f * brushStrength + Vector3.Dot(up, rhs) * Input.GetAxis("Mouse Y") * Time.deltaTime * 3f * brushStrength;
					for (int k = 0; k < array2.Length; k++)
					{
						num6++;
						if (num6 >= brushSize)
						{
							num7++;
							num6 = 0;
						}
						float num11 = Vector2.Distance(new Vector2(num6, num7), new Vector2((float)brushSize * 0.5f, (float)brushSize * 0.5f));
						float num12 = ((num11 > (float)brushSize * 0.5f) ? 0f : (1f - num11 / ((float)brushSize * 0.5f)));
						if (tool == 4)
						{
							array2[k] = pixels2[k] + new Color(num8 * num12, num9 * num12, num10 * num12, pixels2[k].a);
						}
						if (tool == 5)
						{
							array2[k] = Vector4.Max(pixels2[k] - new Color(0f, 0f, 0f, num12 * brushStrength * Time.deltaTime * brushStrength), Vector4.zero);
						}
					}
					perMaterialData[target.materialProfileIndex].furData1.SetPixels((int)Mathf.Clamp(vector.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize, array2);
					perMaterialData[target.materialProfileIndex].furData1.Apply();
				}
			}
		}
		if (Input.GetMouseButton(1))
		{
			isPainting = true;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo2, 16f))
			{
				if (tool < 4)
				{
					Vector2 vector2 = ((num == 0) ? hitInfo2.textureCoord : hitInfo2.textureCoord2) * textureSize;
					Color[] array3 = new Color[brushSize * brushSize];
					Color[] pixels3 = perMaterialData[target.materialProfileIndex].furData0.GetPixels((int)Mathf.Clamp(vector2.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector2.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize);
					int num13 = 0;
					int num14 = 0;
					for (int l = 0; l < array3.Length; l++)
					{
						num13++;
						if (num13 >= brushSize)
						{
							num14++;
							num13 = 0;
						}
						float num15 = Vector2.Distance(new Vector2(num13, num14), new Vector2((float)brushSize * 0.5f, (float)brushSize * 0.5f));
						float num16 = ((num15 > (float)brushSize * 0.5f) ? 0f : (1f - num15 / ((float)brushSize * 0.5f)));
						switch (tool)
						{
						case 0:
							array3[l] = Vector4.Max(pixels3[l] - new Color(1f * num16, 0f, 0f, 0f), new Vector4(0f, 0.1f, 0f, 0.05f));
							break;
						case 1:
							array3[l] = Vector4.Max(pixels3[l] - new Color(0f, num16 * brushStrength * Time.deltaTime * brushStrength, 0f, 0f), new Vector4(0f, 0.1f, 0f, 0.05f));
							break;
						case 2:
							array3[l] = Vector4.Max(pixels3[l] - new Color(0f, 0f, num16 * brushStrength * Time.deltaTime * brushStrength, 0f), new Vector4(0f, 0.1f, 0f, 0.05f));
							break;
						case 3:
							array3[l] = Vector4.Max(pixels3[l] - new Color(0f, 0f, 0f, num16 * brushStrength * Time.deltaTime * brushStrength), new Vector4(0f, 0.05f, 0f, 0.05f));
							break;
						}
					}
					perMaterialData[target.materialProfileIndex].furData0.SetPixels((int)Mathf.Clamp(vector2.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector2.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize, array3);
					perMaterialData[target.materialProfileIndex].furData0.Apply();
				}
				else
				{
					Vector2 vector3 = ((num == 0) ? hitInfo2.textureCoord : hitInfo2.textureCoord2) * textureSize;
					Color[] array4 = new Color[brushSize * brushSize];
					Color[] pixels4 = perMaterialData[target.materialProfileIndex].furData1.GetPixels((int)Mathf.Clamp(vector3.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector3.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize);
					int num17 = 0;
					int num18 = 0;
					for (int m = 0; m < array4.Length; m++)
					{
						num17++;
						if (num17 >= brushSize)
						{
							num18++;
							num17 = 0;
						}
						float num19 = Vector2.Distance(new Vector2(num17, num18), new Vector2((float)brushSize * 0.5f, (float)brushSize * 0.5f));
						float num20 = ((num19 > (float)brushSize * 0.5f) ? 0f : (1f - num19 / ((float)brushSize * 0.5f)));
						if (tool == 4)
						{
							array4[m] = Vector4.Lerp(pixels4[m], new Vector4(0.5f, 0.5f, 0.5f, pixels4[m].a), 0.5f * brushStrength * Time.deltaTime);
						}
						if (tool == 5)
						{
							array4[m] = Vector4.Min(pixels4[m] + new Color(0f, 0f, 0f, num20 * brushStrength * Time.deltaTime * brushStrength), Vector4.one);
						}
					}
					perMaterialData[target.materialProfileIndex].furData1.SetPixels((int)Mathf.Clamp(vector3.x - (float)brushSize * 0.5f, 0f, textureSize - brushSize), (int)Mathf.Clamp(vector3.y - (float)brushSize * 0.5f, 0f, textureSize - brushSize), brushSize, brushSize, array4);
					perMaterialData[target.materialProfileIndex].furData1.Apply();
				}
			}
		}
		if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
		{
			isPainting = false;
			perMaterialData[target.materialProfileIndex].undoSpaces.Add(new Texture2D(textureSize, textureSize));
			perMaterialData[target.materialProfileIndex].undoSpaces[perMaterialData[target.materialProfileIndex].undoSpaces.Count - 1] = UnityEngine.Object.Instantiate(perMaterialData[target.materialProfileIndex].furData0);
			if (perMaterialData[target.materialProfileIndex].undoSpaces.Count > 10)
			{
				UnityEngine.Object.DestroyImmediate(perMaterialData[target.materialProfileIndex].undoSpaces[0]);
				perMaterialData[target.materialProfileIndex].undoSpaces.RemoveAt(0);
			}
		}
		if (Input.GetKeyDown(KeyCode.R) && !isPainting && perMaterialData[target.materialProfileIndex].undoSpaces.Count > 1)
		{
			perMaterialData[target.materialProfileIndex].furData0.SetPixels(perMaterialData[target.materialProfileIndex].undoSpaces[perMaterialData[target.materialProfileIndex].undoSpaces.Count - 2].GetPixels());
			perMaterialData[target.materialProfileIndex].furData0.Apply();
			perMaterialData[target.materialProfileIndex].undoSpaces.RemoveAt(perMaterialData[target.materialProfileIndex].undoSpaces.Count - 1);
		}
		if (!(Time.timeSinceLevelLoad > tStep))
		{
			return;
		}
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo3, 16f))
		{
			Vector2 vector4 = ((num == 0) ? hitInfo3.textureCoord : hitInfo3.textureCoord2) * 256f;
			int num21 = brushSize / (textureSize / 256);
			Color[] array5 = new Color[num21 * num21];
			int num22 = 0;
			int num23 = 0;
			for (int n = 0; n < array5.Length; n++)
			{
				num22++;
				if (num22 >= num21)
				{
					num23++;
					num22 = 0;
				}
				float num24 = Vector2.Distance(new Vector2(num22, num23), new Vector2((float)num21 * 0.5f, (float)num21 * 0.5f));
				float num25 = ((num24 > (float)num21 * 0.5f) ? 0f : (1f - num24 / ((float)num21 * 0.5f)));
				array5[n] = Color.cyan * Mathf.Clamp01(num25 * brushStrength) * 0.4f;
			}
			perMaterialData[target.materialProfileIndex].painterTex.SetPixels(new Color[65536]);
			perMaterialData[target.materialProfileIndex].painterTex.SetPixels((int)Mathf.Clamp(vector4.x - (float)num21 * 0.5f, 0f, 256 - num21), (int)Mathf.Clamp(vector4.y - (float)num21 * 0.5f, 0f, 256 - num21), num21, num21, array5);
			perMaterialData[target.materialProfileIndex].painterTex.Apply();
		}
		tStep = Time.timeSinceLevelLoad + 0.1f;
	}

	private void MouseOrbit()
	{
		if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftShift))
		{
			distance = Mathf.Clamp(distance - Input.GetAxis("Mouse ScrollWheel") * 120f * Time.deltaTime, 0.15f, 8f);
		}
		if (!Input.GetKey(KeyCode.LeftShift) && Input.GetKey(rotationKey))
		{
			orbitX += Input.GetAxis("Mouse X") * 150f * distance * 0.02f;
			orbitY -= Input.GetAxis("Mouse Y") * 150f * 0.02f;
		}
		else if (Input.GetKey(KeyCode.LeftShift) && Input.GetKey(movePivotKey))
		{
			origin -= base.transform.rotation * new Vector3(Input.GetAxis("Mouse X") * 10f * Time.deltaTime, Input.GetAxis("Mouse Y") * 10f * Time.deltaTime, 0f);
		}
		orbitY = ClampAngle(orbitY, -90f, 90f);
		Quaternion quaternion = Quaternion.Euler(orbitY, orbitX, 0f);
		Vector3 vector = new Vector3(0f, 0f, 0f - distance);
		Vector3 position = quaternion * vector + origin;
		base.transform.rotation = quaternion;
		base.transform.position = position;
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	private void OnDestroy()
	{
		XFurPainter_PainterData[] array = perMaterialData;
		for (int i = 0; i < array.Length; i++)
		{
			XFurPainter_PainterData xFurPainter_PainterData = array[i];
			if ((bool)xFurPainter_PainterData.originalMat)
			{
				xFurPainter_PainterData.originalMat.DisableKeyword("XFUR_PAINTER");
				if ((bool)xFurPainter_PainterData.originalFDat0)
				{
					xFurPainter_PainterData.originalMat.SetTexture("_FurData0", xFurPainter_PainterData.originalFDat0);
				}
				if ((bool)xFurPainter_PainterData.originalFDat1)
				{
					xFurPainter_PainterData.originalMat.SetTexture("_FurData1", xFurPainter_PainterData.originalFDat1);
				}
			}
		}
		if (!target)
		{
			return;
		}
		Material[] sharedMaterials = target.GetComponent<Renderer>().sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			material.DisableKeyword("XFUR_PAINTER");
		}
		for (int k = 0; k < target.materialProfiles.Length; k++)
		{
			if ((bool)perMaterialData[k].originalFDat0)
			{
				target.materialProfiles[k].originalMat.SetTexture("_FurData0", perMaterialData[k].originalFDat0);
			}
			if ((bool)perMaterialData[k].originalFDat1)
			{
				target.materialProfiles[k].originalMat.SetTexture("_FurData1", perMaterialData[k].originalFDat1);
			}
		}
	}
}
