using UnityEngine;

public class ClientEventHandler : AutoCreateSingleton<ClientEventHandler>
{
	public void HandleEvent(ClientEventId clientEventId, string message)
	{
		EventParamTemplate eventParamTemplate = new EventParamTemplate();
		switch (clientEventId)
		{
		case ClientEventId.MarkPointForDebug:
			Debug.LogErrorFormat("Mark point for client {0}", message);
			break;
		case ClientEventId.Input:
			foreach (char c in message)
			{
				AutoCreateSingleton<InputDisplayer>.singleton.EnqueueServerInput(c);
			}
			eventParamTemplate.AddStringParam(message);
			break;
		case ClientEventId.GameTimeCountingDown:
		{
			string[] array = message.Split('|');
			if (array.Length == 2)
			{
				eventParamTemplate.AddFloatParam(float.Parse(array[0]));
				eventParamTemplate.AddFloatParam(float.Parse(array[1]));
			}
			break;
		}
		case ClientEventId.LoadGameSceneFailed:
			Debug.LogError("Team members not match");
			break;
		case ClientEventId.CountDownStartTime:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ClientEventId.ShowTips:
			eventParamTemplate.AddStringParam(message);
			break;
		case ClientEventId.ReadyToStartGame:
		{
			if (!int.TryParse(message, out var result))
			{
				result = 1;
			}
			eventParamTemplate.AddIntParam(result);
			break;
		}
		}
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.InvokeEvent(clientEventId, eventParamTemplate);
	}
}
