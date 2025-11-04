using System;
using CommandSystem;
using LabApi.Features.Wrappers;

namespace ScpReplacer;

[CommandHandler(typeof(ClientCommandHandler))]
public class ReplaceMeCommand : ICommand
{
	public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
	{
		response = "Must be a player to use this command.";
		if (!Player.TryGet(sender, out Player player)) return false;
		string result = ScpReplacer.Instance.ReplaceHandler.AddScpToReplace(player);
		if (result != null)
		{
			response = result;
			return false;
		}
		response = "You have been marked for replacement. Waiting for a volunteer Class D...";
		return true;
	}

	public string Command { get; } = "replaceme";
	public string[] Aliases { get; } = ["rm"];
	public string Description { get; } = "If you got an SCP role you don't want to play, you can use this command to replace yourself with a volunteer Class D.";
}