using UnityEngine;

[CreateAssetMenu(fileName = "BaseSceneConfig", menuName = "SceneConfig/BaseSceneConfig", order = 1)]
public class BaseSceneConfig : ScriptableObject
{
	[Tooltip("Should auto rotate camera?")]
	public bool isAutoRotateCamera = true;

	[Tooltip("World position for recycle weapon point")]
	public Vector3 recycleWeaponPosition = new Vector3(30f, -10f, 0f);

	[Space]
	[Tooltip("World position for waiting zone")]
	public Vector3 waitingZonePosition = new Vector3(0f, -5f, 0f);

	[Space]
	[Tooltip("Override the shadowmask mode of quality settings")]
	public bool overrideShadowmaskMode = false;

	public ShadowmaskMode shadowmaskMode;

	[Space]
	public float projectileRecycleYMin = -45f;

	public float projectileRecyleXMax = float.MaxValue;

	public float projectileRecyleXMin = float.MinValue;

	public float projectileRecyleZMax = float.MaxValue;

	public float projectileRecyleZMin = float.MinValue;
}
