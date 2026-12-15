namespace BestHTTP.Examples;

internal sealed class Person
{
	public string Name { get; set; }

	public long Age { get; set; }

	public override string ToString()
	{
		return $"[Person Name: '{Name}', Age: {Age.ToString()}]";
	}
}
