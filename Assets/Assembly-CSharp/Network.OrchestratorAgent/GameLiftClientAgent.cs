using System;
using System.Collections.Generic;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.Account;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Utilities;
using UdpKit;
using UnityEngine;

namespace Network.OrchestratorAgent;

public class GameLiftClientAgent : ClientAgent
{
	private HeoGameProperty m_Property = new HeoGameProperty();

	private QueuedQuickMatchTask m_QueuedQuickMatchTask = new QueuedQuickMatchTask();

	public override void CreateRoom(HeoGameProperty roomProperty, Action<CreateRoomStatus> callback)
	{
		if (callback == null)
		{
			Debug.LogError("GameLiftClientAgent.CreateRoom: callback should not be null!");
		}
		else
		{
			CreateRoomByPlacement(roomProperty, callback);
		}
	}

	public override void ListRooms(int size, Action<List<HeoGameProperty>> callback)
	{
		new SearchGameSessionsTask(size, callback).Execute();
	}

	public override void StartQuickMatch(Action<StartQuickMatchResult> callback)
	{
		m_QueuedQuickMatchTask.StartQuickMatch(callback);
	}

	public override void CancelQuickMatch()
	{
		m_QueuedQuickMatchTask.CancelQuickMatch();
	}

	public override void InviteFriend(string id, int seatNumber, string invitationToken)
	{
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			HeoGameProperty heoGameProperty;
			if (false)
			{
				heoGameProperty = new HeoGameProperty();
				heoGameProperty.isLanMode = true;
				heoGameProperty.ip = HelperUtil.GetLocalIPAddress();
				heoGameProperty.port = 27000;
			}
			else
			{
				heoGameProperty = m_Property;
			}
			PlayerFriendsManager.singleton.InviteFriend(id, heoGameProperty, seatNumber, invitationToken);
		}
	}

	public override void ResponseJoinFriendRoom(string id)
	{
		PlayerFriendsManager.singleton.ResponseJoinFriendRoom(id, m_Property);
	}

	public override void ConnectRoom(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback)
	{
		Debug.LogFormat("GameLiftClientAgent.ConnectRoom: room = {0}; token = {1}", room, token);
		if (string.IsNullOrEmpty(token.sessionId[0]))
		{
			VerifiedConnectRoom(room, token, callback);
			return;
		}
		m_Property = room;
		ConnectRoomWithPlayerSession(room, token, callback);
	}

	public override void ConnectRoomAsFirstOne(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback)
	{
		Debug.LogFormat("[GameLiftClientAgent](ConnectRoomAsFirstOne) room = {0}, token = {1}, callback = {2}", room, token, callback);
		AccountManager.singleton.UpdateRoomId(room.id);
		string endpoint = $"{room.ip}:{room.port}";
		ClientManager.singleton.Connect(UdpEndPoint.Parse(endpoint), token);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanConnection = false;
		callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.Connecting, null, null));
	}

	public override void ReconnectRoom(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback)
	{
		Debug.LogFormat("GameLiftClientAgent.ReconnectRoom: room = {0}; token = {1}", room, token);
		new DescribeGameSessionTask(delegate(HeoGameProperty property)
		{
			if (property == null)
			{
				Debug.LogError("ReconnectRoom.DescribeGameSessionByLambdaTask: error!");
				callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.Error, null, null));
			}
			else
			{
				m_Property = property;
				ConnectRoom(property, token, callback);
			}
		}).Execute(room.id);
	}

	public override void GetRoomProperty(string roomId, Action<HeoGameProperty> callback)
	{
		if (string.IsNullOrEmpty(roomId))
		{
			Debug.LogError("GameLiftClientAgent.GetRoomProperty: roomId should not be empty!");
			return;
		}
		if (callback == null)
		{
			Debug.LogError("GameLiftClientAgent.GetRoomProperty: callback should not be empty!");
			return;
		}
		new DescribeGameSessionTask(delegate(HeoGameProperty property)
		{
			if (property == null)
			{
				Debug.LogError("GameLiftClientAgent.GetRoomProperty.UpdateRoomProperty: property is null");
			}
			else
			{
				callback(property);
			}
		}).Execute(roomId);
	}

	public override void TrackRoomProperty(string roomId, Action<HeoGameProperty> callback)
	{
		Debug.LogFormat("TrackRoomProperty: roomId = ${0}", roomId);
		if (callback == null)
		{
			Debug.LogError("GameLiftClientAgent.TrackRoomProperty: callback should not be empty!");
			return;
		}
		if (string.IsNullOrEmpty(roomId) || !GameLiftUtility.IsValidGameSessionId(roomId))
		{
			Debug.LogErrorFormat("GameLiftClientAgent.TrackRoomProperty: roomId is invalid = {0}", roomId);
			callback(null);
			return;
		}
		new TrackGameSessionTask(delegate(HeoGameProperty property)
		{
			if (property == null)
			{
				Debug.LogErrorFormat("GameLiftClientAgent.TrackRoomProperty.TrackGameSessionByLambdaTask: track and check game session failed!");
				callback(null);
			}
			else
			{
				Debug.LogFormat("GameLiftClientAgent.TrackRoomProperty: result = {0}", property);
				callback(property);
			}
		}).Execute(roomId);
	}

	public override void CheckIfPlayerInRoom(Action<CheckIfPlayerInRoomResult> callback)
	{
		AwsLambdaClient.singleton.CheckPlayerSession(delegate(JObject response)
		{
			CheckIfPlayerInRoomResult obj = ((response == null || !AwsLambdaResponseErrorChecker.HasError((string)response["code"])) ? new CheckIfPlayerInRoomResult(CheckIfPlayerInRoomResult.ResultCode.NotInRoom, null, null) : ((!AwsLambdaResponseErrorChecker.IsPlayerSessionAlreadyExistsError((string)response["code"])) ? new CheckIfPlayerInRoomResult(CheckIfPlayerInRoomResult.ResultCode.Error, null, null) : new CheckIfPlayerInRoomResult(CheckIfPlayerInRoomResult.ResultCode.AlreadyInRoom, new HeoGameProperty
			{
				id = (string)response["GameSessionId"],
				ip = (string)response["Ip"],
				port = (int)response["Port"]
			}, (string)response["PlayerSessionId"])));
			callback?.Invoke(obj);
		});
	}

	public override void GetPlayerInfo(string id, Action<GetPlayerInfoResult> callback)
	{
		AwsLambdaClient.singleton.GetBasicData(new List<string> { id }, delegate(JObject result)
		{
			HandlePlayerInfo(id, result, callback);
		});
	}

	private void HandlePlayerInfo(string playerId, JObject info, Action<GetPlayerInfoResult> callback)
	{
		Debug.LogFormat("HandlePlayerInfo: id = {0}, info = {1}", playerId, info);
		GetPlayerInfoResult getPlayerInfoResult;
		if (info == null || AwsLambdaResponseErrorChecker.HasError((string)info["code"]))
		{
			Debug.LogWarningFormat("GameLiftClientAgent.GetPlayerInfo: error = {0}", info);
			getPlayerInfoResult = new GetPlayerInfoResult(GetPlayerInfoResult.GetPlayerInfoCode.Error, info);
		}
		else
		{
			JProperty jProperty = info.Property(playerId);
			getPlayerInfoResult = ((jProperty != null) ? new GetPlayerInfoResult(GetPlayerInfoResult.GetPlayerInfoCode.Success, (JObject)jProperty.Value) : new GetPlayerInfoResult(GetPlayerInfoResult.GetPlayerInfoCode.InvalidPlayerId, null));
		}
		getPlayerInfoResult.id = playerId;
		callback?.Invoke(getPlayerInfoResult);
	}

	private void VerifiedConnectRoom(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback)
	{
		UpdateRoomProperty(room, delegate(bool success)
		{
			if (success)
			{
				Debug.LogFormat("[GameLiftClientAgent] VerifiedConnectRoom, UpdateRoomProperty succeed now room property = {0}", room);
				if (room.curGamerNum >= room.maxGamerNum)
				{
					callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.RoomFull, null, null));
				}
				else if (!string.IsNullOrEmpty(room.pwdHash) && string.IsNullOrEmpty(token.invitationToken))
				{
					if (string.IsNullOrEmpty(token.password))
					{
						callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.PwdWrong, null, null));
					}
					else
					{
						HeoGameProperty.VerifyPwdHash(token.password, room.pwdHash, delegate(bool correct)
						{
							if (correct)
							{
								CreatePlayerSessionAndConnectRoom(room, token, callback);
							}
							else
							{
								callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.PwdWrong, null, null));
							}
						});
					}
				}
				else
				{
					CreatePlayerSessionAndConnectRoom(room, token, callback);
				}
			}
			else
			{
				Debug.LogErrorFormat("ConnectRoom failed, reason: update room property failed");
				callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.Error, null, null));
			}
		});
	}

	private void CreatePlayerSessionAndConnectRoom(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback)
	{
		CreatePlayerSession(room.id, delegate(JObject response)
		{
			if (response == null)
			{
				Debug.LogWarning("CreatePlayerSessionAndConnectRoom.CreatePlayerSession: response is null!");
				callback?.Invoke(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.Error, null, null));
			}
			else if (AwsLambdaResponseErrorChecker.IsInvalidVersionError((string)response["code"]))
			{
				Debug.LogFormat("CreatePlayerSessionAndConnectRoom.CreatePlayerSession:invalid version. response = {0}", response);
				callback?.Invoke(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.InvalidVersion, null, null));
			}
			else if (AwsLambdaResponseErrorChecker.IsGameSessionFullError((string)response["code"]))
			{
				Debug.LogFormat("CreatePlayerSessionAndConnectRoom.CreatePlayerSession:game session full. response = {0}", response);
				callback?.Invoke(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.RoomFull, null, null));
			}
			else if (AwsLambdaResponseErrorChecker.IsWrongRoomError((string)response["code"]))
			{
				Debug.LogFormat("CreatePlayerSessionAndConnectRoom.CreatePlayerSession:game session exited. response = {0}", response);
				callback?.Invoke(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.GameExited, null, null));
			}
			else if (AwsLambdaResponseErrorChecker.IsPlayerSessionAlreadyExistsError((string)response["code"]))
			{
				Debug.LogFormat("CreatePlayerSessionAndConnectRoom.CreatePlayerSession: player session already exists. response = {0}", response);
				if (!string.IsNullOrEmpty(token.sessionId[0]) && token.sessionId[0].Equals((string)response["PlayerSessionId"]))
				{
					ConnectRoomWithPlayerSession(room, token, callback);
				}
				else
				{
					ConnectRoomResult obj = new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.GamerAlreadyInGame, new HeoGameProperty
					{
						id = (string)response["GameSessionId"],
						ip = (string)response["Ip"],
						port = (int)response["Port"]
					}, (string)response["PlayerSessionId"]);
					callback?.Invoke(obj);
				}
			}
			else
			{
				token.sessionId[0] = (string)response["PlayerSessionId"];
				ConnectRoomWithPlayerSession(room, token, callback);
			}
		});
	}

	private void ConnectRoomWithPlayerSession(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback)
	{
		Debug.LogFormat("GameLiftClientAgent.ConnectRoomWithPlayerSession: Connect to {0}:{1} with id = {2}", room.ip, room.port, room.id);
		AccountManager.singleton.UpdateRoomId(room.id);
		string endpoint = $"{room.ip}:{room.port}";
		ClientManager.singleton.Connect(UdpEndPoint.Parse(endpoint), token);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanConnection = false;
		callback(new ConnectRoomResult(ConnectRoomResult.ConnectRoomResultCode.Connecting, null, null));
	}

	private void CreatePlayerSession(string gameSessionId, Action<JObject> callback)
	{
		Debug.Log("GameLiftClientAgent.CreatePlayerSession");
		AwsLambdaClient.singleton.CreatePlayerSession(gameSessionId, delegate(JObject response)
		{
			Debug.LogFormat("GameLiftClientAgent.CreatePlayerSession.CreatePlayerSession: response = {0}", response);
			if (callback == null)
			{
				Debug.LogError("GameLiftClientAgent.CreatePlayerSession.CreatePlayerSession: callback is null!");
			}
			else if (response == null)
			{
				callback(null);
			}
			else if (AwsLambdaResponseErrorChecker.HasError((string)response["code"]))
			{
				if (AwsLambdaResponseErrorChecker.IsPlayerSessionAlreadyExistsError((string)response["code"]) || AwsLambdaResponseErrorChecker.IsInvalidVersionError((string)response["code"]) || AwsLambdaResponseErrorChecker.IsGameSessionFullError((string)response["code"]) || AwsLambdaResponseErrorChecker.IsWrongRoomError((string)response["code"]))
				{
					callback(response);
				}
				else
				{
					callback(null);
				}
			}
			else
			{
				Debug.LogFormat("CreatePlayerSession: success");
				callback(response);
			}
		});
	}

	private void UpdateRoomProperty(HeoGameProperty roomProperty, Action<bool> callback)
	{
		new TrackGameSessionTask(delegate(HeoGameProperty property)
		{
			if (property == null)
			{
				Debug.LogErrorFormat("GameLiftClientAgent.ConnectRoom.TrackGameSessionByLambdaTask: track and check game session failed!");
				callback?.Invoke(obj: false);
			}
			else
			{
				roomProperty.CloneValue(property);
				m_Property = roomProperty;
				callback?.Invoke(obj: true);
			}
		}).Execute(roomProperty.id);
	}

	private void CreateRoomByPlacement(HeoGameProperty roomProperty, Action<CreateRoomStatus> callback)
	{
		string placementId = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
		placementId = placementId.Substring(0, 48);
		AwsLambdaClient.singleton.CreateRoom(placementId, roomProperty.maxGamerNum, roomProperty.Serialize(), delegate(JObject response)
		{
			if (response == null)
			{
				Debug.LogError("GameLiftClientAgent.CreateRoomByPlacement: empty response");
				callback(new CreateRoomStatus
				{
					status = CreateRoomStatus.Status.Error,
					errorReason = CreateRoomStatus.ErrorReason.NetworkError
				});
			}
			else if (AwsLambdaResponseErrorChecker.HasError((string)response["code"]))
			{
				if (AwsLambdaResponseErrorChecker.IsCreateGameSessionTooFrequentlyError((string)response["code"]))
				{
					callback(new CreateRoomStatus
					{
						status = CreateRoomStatus.Status.Error,
						errorReason = CreateRoomStatus.ErrorReason.TooFrequently
					});
				}
				else if (AwsLambdaResponseErrorChecker.IsInvalidVersionError((string)response["code"]))
				{
					callback(new CreateRoomStatus
					{
						status = CreateRoomStatus.Status.Error,
						errorReason = CreateRoomStatus.ErrorReason.InvalidVersion
					});
				}
				else if (AwsLambdaResponseErrorChecker.IsPlayerSessionAlreadyExistsError((string)response["code"]))
				{
					Debug.LogFormat("GameLiftClientAgent.CreateRoomByPlacement: player session already exists. response = {0}", response);
					HeoGameProperty roomProperty2 = new HeoGameProperty
					{
						id = (string)response["GameSessionId"],
						ip = (string)response["Ip"],
						port = (int)response["Port"]
					};
					CreateRoomStatus obj = new CreateRoomStatus
					{
						roomProperty = roomProperty2,
						status = CreateRoomStatus.Status.Error,
						errorReason = CreateRoomStatus.ErrorReason.GamerAlreadyInGame,
						playerSessionId = (string)response["PlayerSessionId"]
					};
					callback(obj);
				}
				else
				{
					Debug.LogErrorFormat("GameLiftClientAgent.CreateRoomByPlacement: error! response = {0}", response);
					callback(new CreateRoomStatus
					{
						status = CreateRoomStatus.Status.Error,
						errorReason = CreateRoomStatus.ErrorReason.NetworkError
					});
				}
			}
			else
			{
				Debug.LogFormat("GameLiftClientAgent.CreateRoomByPlacement.CreateGameSessionPlacement: start creating");
				new CheckGameSessionPlacementTask(placementId, delegate(CheckGameSessionPlacementResult checkResult)
				{
					if (checkResult.code == CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Error)
					{
						Debug.LogErrorFormat("GameLiftClientAgent.CreateRoomWithPlayer.CheckGameSessionPlacementTask: fail!");
						callback(new CreateRoomStatus
						{
							status = CreateRoomStatus.Status.Error,
							errorReason = CreateRoomStatus.ErrorReason.NetworkError
						});
					}
					else if (checkResult.code == CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Overtime)
					{
						Debug.LogErrorFormat("GameLiftClientAgent.CreateRoomWithPlayer.CheckGameSessionPlacementTask: overtime!");
						callback(new CreateRoomStatus
						{
							status = CreateRoomStatus.Status.Error,
							errorReason = CreateRoomStatus.ErrorReason.Overtime
						});
					}
					else
					{
						CreateRoomStatus createRoomStatus = new CreateRoomStatus();
						JObject jObject = (JObject)checkResult.response["GameSessionPlacement"];
						m_Property = new HeoGameProperty
						{
							placementId = (string)jObject["PlacementId"],
							ip = (string)jObject["Ip"],
							port = (int)jObject["Port"]
						};
						createRoomStatus.roomProperty = m_Property;
						createRoomStatus.status = CreateRoomStatus.Status.Success;
						callback(createRoomStatus);
					}
				}).Execute();
			}
		});
	}

	public override void UpdateRoundCount(float count, RoundType type)
	{
	}

	public override void ClearPreviousGameConnectData()
	{
		AwsLambdaClient.singleton.ClearPlayerSession(delegate(JObject response)
		{
			Debug.LogFormat("ClearPreviousGameConnectData: {0}", response);
		});
	}
}
