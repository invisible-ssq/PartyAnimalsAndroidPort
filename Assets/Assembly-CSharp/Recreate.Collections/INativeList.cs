namespace Recreate.Collections;

public interface INativeList<T> where T : struct
{
	int Length { get; set; }

	int Capacity { get; set; }

	T this[int index] { get; set; }

	ref T ElementAt(int index);
}
