using UnityEngine;

namespace AsImpL;

public class MaterialData
{
	public string materialName;

	public Color ambientColor;

	public Color diffuseColor;

	public Color specularColor;

	public Color emissiveColor;

	public float shininess = 0f;

	public float overallAlpha = 1f;

	public int illumType = 0;

	public bool hasReflectionTex = false;

	public string diffuseTexPath;

	public Texture2D diffuseTex;

	public string bumpTexPath;

	public Texture2D bumpTex;

	public string specularTexPath;

	public Texture2D specularTex;

	public string opacityTexPath;

	public Texture2D opacityTex;
}
