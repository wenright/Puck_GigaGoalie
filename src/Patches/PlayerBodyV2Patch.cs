using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace GigaGoalie;

[HarmonyPatch(typeof(PlayerBodyV2))]
public static class PlayerBodyV2_Patch
{
    public static bool grappleActive = false;

    public static float cooldown = 10.0f;

    [HarmonyPostfix]
    [HarmonyPatch("OnNetworkPostSpawn")]
    public static void Patch_PlayerBodyV2_OnNetworkPostSpawn(PlayerBodyV2 __instance)
    {
        if (!(NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsHost)) return;
        grappleActive = false;
    }

    [HarmonyPostfix]
    [HarmonyPatch("FixedUpdate")]
    public static void Patch_PlayerBodyV2_FixedUpdate(PlayerBodyV2 __instance)
    {
        if (!(NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsHost)) return;
        if (GameManager.Instance.Phase != GamePhase.Playing) return;
        if (!grappleActive) return;
        if (__instance.Player.Role.Value != PlayerRole.Goalie) return;

        float grappleSpeed = 23.0f;
        Vector3 grappleTarget = Grapple.GetTargetGoalPosition();
        
        Vector3 directionFromPlayer = (__instance.transform.position - grappleTarget).normalized;
        __instance.Rigidbody.linearVelocity = -directionFromPlayer * grappleSpeed;

        // Grapple should end early if we reach the goal
        if (Vector3.Distance(grappleTarget, __instance.transform.position) < 3f)
        {
            __instance.Rigidbody.linearVelocity = Vector3.zero;
            grappleActive = false;
        }
    }


    // Handles Rage powerup, and ending glue on collisions
    [HarmonyPrefix]
    [HarmonyPatch("OnCollisionEnter")]
    public static bool Patch_OnCollisionEnter(Collision collision, PlayerBodyV2 __instance)
    {
        if (!(NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsHost)) return Constants.CONTINUE;
        if (__instance.Player.Role.Value != PlayerRole.Goalie) return Constants.CONTINUE;
        if (grappleActive) return Constants.CONTINUE;

        PlayerBodyV2 collidingPlayer = collision.gameObject.GetComponent<PlayerBodyV2>();
        if (!collidingPlayer) return Constants.CONTINUE;

        float knockbackPower = 8.0f;
        collidingPlayer.Rigidbody.AddForceAtPosition(-collision.relativeVelocity.normalized * knockbackPower, __instance.Rigidbody.worldCenterOfMass + __instance.transform.up * 0.5f, ForceMode.VelocityChange);
        collidingPlayer.Rigidbody.AddForce(Vector3.up * 15.0f);

        return Constants.SKIP;
    }
}