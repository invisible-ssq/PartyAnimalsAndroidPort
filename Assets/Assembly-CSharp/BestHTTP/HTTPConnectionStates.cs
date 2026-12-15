namespace BestHTTP;

public enum HTTPConnectionStates
{
	Initial,
	Processing,
	Redirected,
	Upgraded,
	WaitForProtocolShutdown,
	WaitForRecycle,
	Free,
	AbortRequested,
	TimedOut,
	Closed
}
