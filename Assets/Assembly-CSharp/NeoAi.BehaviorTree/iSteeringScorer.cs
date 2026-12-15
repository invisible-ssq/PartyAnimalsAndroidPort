namespace NeoAi.BehaviorTree;

public interface iSteeringScorer
{
	float CalculateSteeringScore();

	bool IsValid();
}
