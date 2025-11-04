using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.CustomHandlers;

namespace ScpReplacer;

public class EventListener : CustomEventsHandler
{
	private static ReplaceHandler ReplaceHandler => ScpReplacer.Instance.ReplaceHandler;

	public override void OnServerRoundStarted()
	{
		ReplaceHandler.Reset();
		ReplaceHandler.Start();
	}

	public override void OnServerRoundEnding(RoundEndingEventArgs ev)
	{
		ReplaceHandler.Reset();
	}
}