using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class SkinParameter
{
	[Key(0)]
	public int maxHealth { get; set; }

	[Key(1)]
	public int maxPower { get; set; }

	[Key(2)]
	public int powerConsumptionSpeed { get; set; }

	[Key(3)]
	public int powerRegenerationSpeed { get; set; }

	[Key(4)]
	public int healthRecoverSpeed { get; set; }

	[Key(5)]
	public int dizzyRecoverSpeed { get; set; }

	[Key(6)]
	public int antiElectrifiedMinDuration { get; set; }

	[Key(7)]
	public int antiElectrifiedMaxDuration { get; set; }

	[Key(8)]
	public int antiElectrifiedRiseSpeed { get; set; }

	[Key(9)]
	public int antiElectrifiedDropSpeed { get; set; }

	[Key(10)]
	public string customBankName { get; set; }

	[Key(11)]
	public string standingId { get; set; }

	[Key(12)]
	public string walkingId { get; set; }

	[Key(13)]
	public string runningId { get; set; }

	[Key(14)]
	public bool useDefaultSound { get; set; }

	[Key(15)]
	public float speedThresholdL1 { get; set; }

	[Key(16)]
	public float speedThresholdL2 { get; set; }

	[Key(17)]
	public float speedThresholdL3 { get; set; }
}
