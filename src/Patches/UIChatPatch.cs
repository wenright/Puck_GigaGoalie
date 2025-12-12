using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using HarmonyLib;
using Unity.Netcode;

namespace GigaGoalie;

[HarmonyPatch(typeof(UIChat), "Server_ProcessPlayerChatMessage")]
public static class UIChatPatch
{
  [HarmonyPrefix]
  public static bool Patch_UIChat_Server_ProcessPlayerChatMessage(Player player, string message, ulong clientId, bool useTeamChat, bool isMuted, SerializedDictionary<int, string[]> ___quickChatMessages, UIChat __instance)
  {
    if (!(NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsHost)) return Constants.CONTINUE;
    if (player.Role.Value != PlayerRole.Goalie) return Constants.CONTINUE;
    if (message != ___quickChatMessages[0][3]) return Constants.CONTINUE;
    if (PuckManager.Instance.GetPucks().Count != 1) return Constants.CONTINUE;
    if (!Grapple.CanUse(player.transform.position)) return Constants.CONTINUE;

    List<Player> players = PlayerManager.Instance.GetPlayers().FindAll(player => player.Team.Value == PlayerTeam.Blue || player.Team.Value == PlayerTeam.Red);
    List<Player> goalies = players.FindAll(player => player.Role.Value == PlayerRole.Goalie);
    if (goalies.Count != 1) return Constants.CONTINUE;

    PlayerBodyV2_Patch.grappleActive = true;
    __instance.Server_ChatMessageRpc($"{__instance.WrapPlayerUsername(player)}: <b><color=green>Defending!</color></b>", __instance.RpcTarget.ClientsAndHost);

    return Constants.SKIP;
  }
}
