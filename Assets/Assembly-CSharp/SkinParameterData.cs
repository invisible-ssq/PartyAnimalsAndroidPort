public class SkinParameterData
{
	private static SkinParameterData m_DefaultSkinParameterData = new SkinParameterData();

	public string skinName = string.Empty;

	public int maxHealth = 100;

	public int maxPower = 100;

	public int powerConsumptionSpeed = 100;

	public int powerRegenerationSpeed = 100;

	public int healthRecoverSpeed = 1;

	public int dizzyRecoverSpeed = 100;

	public int antiElectrifiedMinDuration = 100;

	public int antiElectrifiedMaxDuration = 100;

	public int antiElectrifiedRiseSpeed = 100;

	public int antiElectrifiedDropSpeed = 100;

	public string customBankName = string.Empty;

	public string standingId = string.Empty;

	public string walkingId = string.Empty;

	public string runningId = string.Empty;

	public bool useDefaultSound = true;

	public float speedThresholdL1 = 0f;

	public float speedThresholdL2 = 3f;

	public float speedThresholdL3 = 15f;

	public static SkinParameterData defaultSkinParameterData => m_DefaultSkinParameterData;
}
