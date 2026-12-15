public interface IEventHandler<T>
{
	void HandleEvent(T eventId, EventParamTemplate eventTemplate);
}
