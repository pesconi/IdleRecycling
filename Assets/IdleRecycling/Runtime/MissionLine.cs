using System;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The mission's one line (D19): what the mission now asks, how far it is and the reward's icon. Written into a fixed
    /// buffer, so the HUD's strip and the home panel's read the same words without allocating.
    /// </summary>
    public static class MissionLine
    {
        /// <summary>Fills <paramref name="line"/>; the caller writes it where it shows.</summary>
        public static void Write(HudText line, MissionChain missions, string seedTag, string coinTag)
        {
            int target = (int)Math.Round(missions.Target);
            HudText what = line.Arg(0).Clear();
            what.Arg(0).Clear().Append(target);
            bool one = target == 1;
            switch (missions.Kind)
            {
                case MissionKind.Buy:
                    if (missions.Arg >= 0)
                    {
                        what.Arg(1).Clear().Append(GameTexts.Get(LineHud.UpgradeNames[Mathf.Clamp(missions.Arg, 0, LineHud.UpgradeNames.Length - 1)]));
                        what.Format(GameTexts.Get(one ? "mission.buy_level.one" : "mission.buy_level.other"));
                    }
                    else
                    {
                        what.Format(GameTexts.Get(one ? "mission.buy_any.one" : "mission.buy_any.other"));
                    }

                    break;
                case MissionKind.ModelChange:
                    what.Format(GameTexts.Get(one ? "mission.model.one" : "mission.model.other"));
                    break;
                case MissionKind.CleanArea:
                    what.Format(GameTexts.Get(one ? "mission.area.one" : "mission.area.other"));
                    break;
                case MissionKind.Protect:
                    what.Format(GameTexts.Get(one ? "mission.protect.one" : "mission.protect.other"));
                    break;
                case MissionKind.Find:
                    what.Format(GameTexts.Get(one ? "mission.find.one" : "mission.find.other"));
                    break;
                default:
                    what.Format(GameTexts.Get(one ? "mission.swat.one" : "mission.swat.other"));
                    break;
            }

            line.Clear().Format(GameTexts.Get("mission.line"));
            line.Append("  <size=80%>").Append((int)Math.Floor(missions.Count)).Append('/').Append(target);
            line.Append("  +").Append(missions.PaysSeeds ? seedTag : coinTag).Append("</size>");
        }
    }
}
