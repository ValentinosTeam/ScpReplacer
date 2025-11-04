using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using PlayerRoles.PlayableScps.Scp079;
using Random = UnityEngine.Random;

namespace ScpReplacer;

public class ReplaceHandler
{
	private readonly List<(string, Player)> _scpsToReplace = new();
	private readonly List<(string, Player)> _volunteers = new();
	private readonly List<CoroutineHandle> _handles = new();
	private bool _replacementsLocked = false;

	public ReplaceHandler()
	{
		Reset();
	}

	public void Reset()
	{
		_scpsToReplace.Clear();
		_volunteers.Clear();
		_replacementsLocked = true;
		foreach (CoroutineHandle handle in _handles) Timing.KillCoroutines(handle);
		_handles.Clear();
	}

	public void Start()
	{
		_replacementsLocked = false;
		_handles.Add(Timing.RunCoroutine(LockReplacements()));
	}

	public string AddScpToReplace(Player player)
	{
		if (!player.IsSCP || player.Role == RoleTypeId.Scp0492) return "Only main SCP roles can be replaced.";
		if (_scpsToReplace.Any(t => t.Item2 == player)) return "You have already been marked for replacement.";
		if (_replacementsLocked) return "Replacements are currently locked. Please wait for the next round.";
		_scpsToReplace.Add((player.Role.ToString(), player));
		AnnounceScpFreed(player);
		ConfirmReplacement(player);
		_handles.Add(Timing.RunCoroutine(ReplaceScp(player)));
		return null;
	}
	public string AddVolunteer(Player player, string scpRole)
	{
		if (player.Role != RoleTypeId.ClassD) return "Only Class D players can volunteer to replace SCPs.";
		if (_volunteers.Any(t => t.Item2 == player)) return "You have already volunteered to replace an SCP.";
		bool scpToReplaceExists = _scpsToReplace.Any(tuple => tuple.Item1 == scpRole);
		if (!scpToReplaceExists) return "No SCP of this role is currently marked for replacement.";
		_volunteers.Add((scpRole, player));
		ConfirmVolunteering(player, scpRole);
		return null;
	}

	private IEnumerator<float> ReplaceScp(Player scp)
	{
		yield return Timing.WaitForSeconds(60f);
		List<Player> potentialVolunteers = _volunteers.Where(t => t.Item1 == scp.Role.ToString()).Select(t => t.Item2).OrderBy(_ => Random.value).ToList();
		Player selectedVolunteer = potentialVolunteers.FirstOrDefault();
		if (selectedVolunteer != null)
		{
			SwapRoles(scp, selectedVolunteer);
			AnnounceScpReplaced(scp, selectedVolunteer);
		}
		else
		{
			NotifyNoVolunteers(scp);
		}

	}
	private IEnumerator<float> LockReplacements()
	{
		yield return Timing.WaitForSeconds(60f);
		_replacementsLocked = true;
	}

	private void SwapRoles(Player scp, Player volunteer)
	{
		var humanHp = volunteer.Health;
		var humanPos = volunteer.Position;
		var humanRot = volunteer.Rotation;
		var humanInventory = volunteer.Items.ToList();

		if (scp.RoleBase is Scp079Role scp079)
		{
			scp079.SubroutineModule.TryGetSubroutine(out Scp079TierManager tierManager);
			scp079.SubroutineModule.TryGetSubroutine(out Scp079AuxManager auxManager);
			var exp = tierManager.TotalExp;
			// var camera = scp079.CameraPosition;
			var power = auxManager.CurrentAux;

			volunteer.SetRole(RoleTypeId.Scp079, RoleChangeReason.RemoteAdmin, RoleSpawnFlags.None);
			var newScp079 = volunteer.RoleBase as Scp079Role;
			if (newScp079 != null)
			{
				newScp079.SubroutineModule.TryGetSubroutine(out Scp079TierManager newTierManager);
				newScp079.SubroutineModule.TryGetSubroutine(out Scp079AuxManager newAuxManager);
				newTierManager.TotalExp = exp;
				newAuxManager.CurrentAux = power;
			}
		}
		else
		{
			volunteer.SetRole(scp.Role, RoleChangeReason.RemoteAdmin, RoleSpawnFlags.None);
			volunteer.Health = scp.Health;
			volunteer.Position = scp.Position;
			volunteer.Rotation = scp.Rotation;
			volunteer.HumeShield = scp.HumeShield;
		}
		scp.SetRole(RoleTypeId.ClassD, RoleChangeReason.RemoteAdmin, RoleSpawnFlags.None);
		scp.Health = humanHp;
		scp.Position = humanPos;
		scp.Rotation = humanRot;
		foreach (Item item in humanInventory) scp.AddItem(item.Type);
	}

	private void AnnounceScpFreed(Player scp)
	{
		foreach (Player player in Player.List)
		{
			if (player.Role == RoleTypeId.ClassD)
			{
				Server.SendBroadcast(player, $"write the command '.replace {scp.Role.ToString()}' to replace the {scp.Nickname}", 10);
			}
		}
	}
	private void AnnounceScpReplaced(Player scp, Player volunteer)
	{
		foreach (Player player in Player.List)
		{
			Server.SendBroadcast(player, $"{volunteer.Nickname} has replaced {scp.Nickname} as {volunteer.Role.ToString()}", 10);
		}
	}
	private void ConfirmReplacement(Player scp)
	{
		Server.SendBroadcast(scp, $"Your role will be replaced soon. Please wait for a volunteer to replace you.", 10);
	}
	private void ConfirmVolunteering(Player volunteer, string scpRole)
	{
		Server.SendBroadcast(volunteer, $"You have volunteered to replace a {scpRole}. Please wait to be assigned.", 10);
	}
	private void NotifyNoVolunteers(Player scp)
	{
		Server.SendBroadcast(scp, "No volunteers were found to replace you. You will continue your role.", 10);
	}

}