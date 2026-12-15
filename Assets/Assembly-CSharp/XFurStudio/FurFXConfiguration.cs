using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public struct FurFXConfiguration
{
	public int fxMode;

	public bool vanishOverTime;

	public bool windAffected;

	public bool clumpFur;

	public Texture2D globalTexture;

	public Texture2D furNormals;

	public Vector3 direction;

	public float fxIntensity;

	public float vanishingTime;

	public Color fxSpecSmooth;

	public float furPenetration;

	public Color fxColor;

	public float normalFalloff;

	public FurFXConfiguration(int mode, bool vanishMode, Color mainColor, Color specSmooth, float vanishTime = 10f, bool wind = true, bool clumps = true, Texture2D tex = null, float intensity = 1f, float furP = 0.6f)
	{
		fxMode = mode;
		vanishOverTime = vanishMode;
		vanishingTime = vanishTime;
		windAffected = wind;
		clumpFur = clumps;
		globalTexture = tex;
		direction = Vector3.down;
		fxIntensity = intensity;
		fxSpecSmooth = specSmooth;
		furPenetration = furP;
		furNormals = null;
		fxColor = mainColor;
		normalFalloff = 0.45f;
	}
}
