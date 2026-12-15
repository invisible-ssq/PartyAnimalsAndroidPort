namespace GreenEffect;

public interface IEffectTarget
{
	string effectName { get; }

	bool isPlaying { get; }

	void Play();
}
