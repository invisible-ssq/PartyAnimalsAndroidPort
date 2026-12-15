public class GameConfigManager : SingletonMonoBehaviour<GameConfigManager>
{
	public int modeForCtf;

	protected override void Awake()
	{
		base.Awake();
		modeForCtf = SingletonMonoBehaviour<StaticGameInfo>.singleton.modeForCtf;
	}
}
