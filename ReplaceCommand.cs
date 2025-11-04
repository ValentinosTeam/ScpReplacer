using System;
using CommandSystem;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace ScpReplacer;

[CommandHandler(typeof(ClientCommandHandler))]
public class ReplaceCommand : ICommand
{
	public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
	{
		response = "Must be a player to use this command.";
		if (!Player.TryGet(sender, out Player player)) return false;
		if (arguments.Count < 1)
		{
			response = "You must specify the SCP role you want to be replaced for. Example: .replace Scp049";
			return false;
		}
		Logger.Info($"{player.Nickname} is attempting to volunteer to replace {arguments.At(0)}");
		string result = ScpReplacer.Instance.ReplaceHandler.AddVolunteer(player, arguments.At(0));
		if (result != null)
		{
			response = result;
			return false;
		}
		response = "You have volunteered to replace an SCP player. Wait until a volunteer is selected...";
		return true;
	}

	public string Command { get; } = "replace";
	public string[] Aliases { get; } = { "rep" };
	public string Description { get; } = "If an SCP player is available for replacement, replace yourself with them.";
}