using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace GigaGoalie;

public static class Grapple
{
  public static bool CanUse(Vector3 goaliePosition)
  {
    Vector3 target = GetTargetGoalPosition();

    return Vector3.Distance(goaliePosition, target) > 5.0f;
  }

  public static Vector3 GetTargetGoalPosition()
  {
    PlayerTeam puckSide = GetPuckTeam();
    Goal[] goals = GameObject.FindObjectsByType<Goal>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
    Goal targetGoal = goals.First(goal =>
    {
      PlayerTeam? goalSide = Traverse.Create(goal).Field("Team").GetValue() as PlayerTeam?;
      return goalSide == puckSide;
    });

    return targetGoal.transform.position;
  }

  public static PlayerTeam GetPuckTeam()
  {
    Puck mainPuck = PuckManager.Instance.GetPuck();

    if (mainPuck.transform.position.z > 0.0f)
    {
      return PlayerTeam.Blue;
    }

    return PlayerTeam.Red;
  }
}
