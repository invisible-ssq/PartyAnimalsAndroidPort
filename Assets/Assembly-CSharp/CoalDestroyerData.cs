public class CoalDestroyerData
{
	public Coal coal;

	public float stayTime;

	public int inTriggerCount = 0;

	public override string ToString()
	{
		return coal.gameObject.name;
	}
}
