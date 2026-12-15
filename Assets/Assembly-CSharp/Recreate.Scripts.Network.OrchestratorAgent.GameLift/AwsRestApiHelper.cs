using System;
using Amazon.GameLift.Model;
using Aws.GameLift.Server.Model;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift;

public class AwsRestApiHelper
{
	public static void CheckQuickMatch(DescribeMatchmakingRequest request, Action<DescribeMatchmakingResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void CreateNewRoom(CreateGameSessionRequest request, Action<CreateGameSessionResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void StartGameSessionPlacement(StartGameSessionPlacementRequest request, Action<StartGameSessionPlacementResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void DescribeGameSessionPlacement(DescribeGameSessionPlacementRequest request, Action<DescribeGameSessionPlacementResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void StopMatchMaking(StopMatchmakingRequest request, Action<string> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void StartBackFill(Aws.GameLift.Server.Model.StartMatchBackfillRequest request, Action<string> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void StartQuickMatch(StartMatchmakingRequest request, Action<StartMatchmakingResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void SearchGameSession(SearchGameSessionsRequest request, ref string token)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void DescribeGameSession(DescribeGameSessionDetailsRequest request, Action<DescribeGameSessionDetailsResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void CreatePlayerSession(CreatePlayerSessionRequest request, Action<CreatePlayerSessionResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}

	public static void UpdateGameSession(UpdateGameSessionRequest request, Action<UpdateGameSessionResponse> callback)
	{
		throw new NotSupportedException("Cannot be called on Client");
	}
}
