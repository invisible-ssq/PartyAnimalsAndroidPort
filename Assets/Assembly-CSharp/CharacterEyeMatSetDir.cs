using UnityEngine;

public static class CharacterEyeMatSetDir
{
	private static readonly int EyeOrientionID = Shader.PropertyToID("_EyeOri");

	private static readonly int EyePositionID = Shader.PropertyToID("_EyeCenterPos");

	public static void SetMaterialParameters(Material mat, Transform refTransform, Vector3 eyePos)
	{
		mat.SetVector(EyeOrientionID, refTransform.forward);
		mat.SetVector(EyePositionID, eyePos);
	}
}
