namespace Network;

public enum StatusCode
{
	Unknown,
	InvalidPlayerSessionId_Server,
	MigrateServer_Server,
	PasswordIncorrect_Server,
	KickedOut_Server,
	RoomFull_Server,
	ForceEnd_Server,
	ExitGame_Room_Custom_Server,
	AwayFromKeyboard_Room_Server,
	AwayFromKeyboard_Game_QuickMatch_Server,
	AwayFromKeyboard_Game_Room_Server,
	DisconnectForJoinOrAcceptInvite_Server,
	Esc_Room_Server,
	Esc_Match_Server,
	DisconnectForLoadingTooLong_Client,
	DisconnectForJoinOrAcceptInvite_Client
}
