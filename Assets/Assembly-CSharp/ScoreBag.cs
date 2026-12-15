using UnityEngine;

public class ScoreBag : MonoBehaviour
{
	public enum BagType
	{
		Unknown,
		TypeA,
		TypeB
	}

	public BagType bagType = BagType.Unknown;

	public bool isInvalid { get; set; }
}
