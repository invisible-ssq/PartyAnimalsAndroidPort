using System.Collections.Generic;

public class EventDispatcherTemplate<T>
{
	private Dictionary<T, List<IEventHandler<T>>> m_AllEventHandler = new Dictionary<T, List<IEventHandler<T>>>();

	private Dictionary<T, EventParamTemplate> m_LatestEvents = new Dictionary<T, EventParamTemplate>();

	public void RegisterEvent(T eventId, IEventHandler<T> eventHandler)
	{
		List<IEventHandler<T>> value = null;
		if (!m_AllEventHandler.TryGetValue(eventId, out value))
		{
			value = new List<IEventHandler<T>>();
			m_AllEventHandler.Add(eventId, value);
		}
		value.Add(eventHandler);
	}

	public void InvokeEvent(T eventId, EventParamTemplate eventTemplate)
	{
		List<IEventHandler<T>> value = null;
		if (m_AllEventHandler.TryGetValue(eventId, out value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				IEventHandler<T> eventHandler = value[i];
				eventHandler.HandleEvent(eventId, eventTemplate);
			}
		}
		if (m_LatestEvents.ContainsKey(eventId))
		{
			m_LatestEvents[eventId] = eventTemplate;
		}
		else
		{
			m_LatestEvents.Add(eventId, eventTemplate);
		}
	}

	public void UnregisterEvent(T eventId, IEventHandler<T> eventHandler)
	{
		List<IEventHandler<T>> value = null;
		if (m_AllEventHandler.TryGetValue(eventId, out value))
		{
			value.Remove(eventHandler);
			if (value.Count == 0)
			{
				m_AllEventHandler.Remove(eventId);
			}
		}
	}

	public EventParamTemplate GetLatestEventParamTemplate(T eventId)
	{
		if (m_LatestEvents.ContainsKey(eventId))
		{
			return m_LatestEvents[eventId];
		}
		return null;
	}

	public void RemoveLatestEvent(T eventId)
	{
		if (m_LatestEvents.ContainsKey(eventId))
		{
			m_LatestEvents.Remove(eventId);
		}
	}
}
