using Rewired.Dev;

namespace RewiredConsts;

public static class Action
{
	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Move Horizontal")]
	public const int Horizontal = 0;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Move Vertical")]
	public const int Vertical = 1;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Jump")]
	public const int Jump = 2;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Punch")]
	public const int Punch = 3;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Headbutt")]
	public const int Headbutt = 4;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Grab")]
	public const int Grab = 9;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Kick")]
	public const int Kick = 5;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "WalkBoost")]
	public const int WalkBoost = 6;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Rotation Horizontal")]
	public const int RotationHorizontal = 14;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Rotation Vertical")]
	public const int RotationVertical = 15;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "SpecialMoves")]
	public const int SpecialMove = 32;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Empty")]
	public const int Empty = 71;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "MouseAction")]
	public const int MouseAction = 73;

	[ActionIdFieldInfo(categoryName = "Default", friendlyName = "Drop Weapon")]
	public const int DropWeapon = 77;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Joystick horizontal in UI")]
	public const int UIHorizontal = 10;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Joystick vertical in UI")]
	public const int UIVertical = 11;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UISubmit")]
	public const int UISubmit = 12;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UICancel")]
	public const int UICancel = 13;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "AddLocalPlayer")]
	public const int AddLocalPlayer = 23;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Pause")]
	public const int Pause = 24;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Last Page")]
	public const int Last = 20;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Next Page")]
	public const int Next = 21;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Action0")]
	public const int UIGamerMenu = 25;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIMoveNext")]
	public const int UIMoveNext = 27;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIMovePrevious")]
	public const int UIMovePrev = 28;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Local Replay")]
	public const int LocalReplay = 30;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Server Replay")]
	public const int ServerReplay = 31;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIPrev")]
	public const int UIPrev = 55;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UINext")]
	public const int UINext = 56;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "LobbySwitch")]
	public const int LobbySwitch = 59;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIButtonX")]
	public const int UIButtonX = 61;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIButtonY")]
	public const int UIButtonY = 62;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Lobby Horizontal")]
	public const int LobbyHorizontal = 65;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Lobby Vertical")]
	public const int LobbyVertical = 66;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIButtonSelect")]
	public const int UIButtonSelect = 69;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIButtonStart")]
	public const int UIButtonStart = 70;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "UIBoard")]
	public const int UIBoard = 75;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Tutorial Respawn")]
	public const int TutorialRespawn = 80;

	[ActionIdFieldInfo(categoryName = "UI", friendlyName = "Tutorial Quit")]
	public const int TutorialQuit = 81;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Left Horizontal")]
	public const int CamLeftHorizontal = 33;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Left Vertical")]
	public const int CamLeftVertical = 34;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Right Horizontal")]
	public const int CamRightHorizontal = 35;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Right Vertical")]
	public const int CamRightVertical = 36;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Sprint")]
	public const int CamSprint = 37;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Arrow Up")]
	public const int ArrowUp = 38;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Arrow Down")]
	public const int ArrowDown = 39;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Arrow Left")]
	public const int ArrowLeft = 48;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Arrow Right")]
	public const int ArrowRight = 49;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Right Up")]
	public const int CamRightUp = 40;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Right Down")]
	public const int CamRightDown = 41;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Mode Switch")]
	public const int CamModeSwitch = 42;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Reset")]
	public const int CamReset = 43;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Refocus")]
	public const int Refocus = 44;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Rise")]
	public const int Rise = 45;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Sink")]
	public const int Sink = 46;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Speed Up")]
	public const int SpeedUp = 50;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Speed Down")]
	public const int SpeedDown = 51;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Start 1")]
	public const int Start1 = 52;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Start 2")]
	public const int Start2 = 53;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Trigger overview")]
	public const int TriggerOverview = 54;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Mouse")]
	public const int CamMouse = 78;

	[ActionIdFieldInfo(categoryName = "Camera", friendlyName = "Cam Mouse Modifier")]
	public const int CamMouseMod = 79;
}
