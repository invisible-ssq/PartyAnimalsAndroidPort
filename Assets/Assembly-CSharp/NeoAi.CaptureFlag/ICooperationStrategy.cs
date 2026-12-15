namespace NeoAi.CaptureFlag;

public interface ICooperationStrategy
{
	float GetSteerDegree(CfSceneController scene);

	void GetProCounts(ICfSceneContext sceneContext, Zone myZone, int team, ref int[] proCounts);
}
