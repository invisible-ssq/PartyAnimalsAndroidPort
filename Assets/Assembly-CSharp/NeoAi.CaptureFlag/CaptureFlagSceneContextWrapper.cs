namespace NeoAi.CaptureFlag;

public class CaptureFlagSceneContextWrapper : SceneContextWrapper
{
	protected ICfSceneContext m_CfContext = null;

	public ICfSceneContext CfContext => m_Context as ICfSceneContext;
}
