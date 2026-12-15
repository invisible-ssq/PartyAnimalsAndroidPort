namespace NeoAi;

public interface IDifficultyContext
{
	void OnOverrideBehaviorUtility(float[] utilitys);

	void OnOverrideDifficultyExecute(object task, float[] paramArray);
}
