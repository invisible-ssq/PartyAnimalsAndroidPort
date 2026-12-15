using UnityEngine;

public class MinMaxAttribute : PropertyAttribute
{
	public int min = 0;

	public int max = 1;

	public MinMaxAttribute(int min, int max)
	{
		this.min = min;
		this.max = max;
	}
}
