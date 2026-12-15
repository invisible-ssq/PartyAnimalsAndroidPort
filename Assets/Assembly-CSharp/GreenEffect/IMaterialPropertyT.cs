namespace GreenEffect;

public interface IMaterialPropertyT<T> : IMaterialProperty
{
	T value { get; set; }
}
