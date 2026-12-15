namespace NeoAi;

public interface IPlayerDescrtiptor<out T> where T : PlayerDescriptor, new()
{
	T GetDesc();
}
