public class RoomItemScrollView : ScrollViewTemplate
{
	public override void Awake()
	{
		base.Awake();
		isInfiniteScrollView = true;
	}

	private void Update()
	{
		MoveRedundantGos();
	}
}
