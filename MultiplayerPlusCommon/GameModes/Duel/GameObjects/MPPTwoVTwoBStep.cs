using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace MultiplayerPlusCommon.GameModes.Duel.GameObjects
{
    public class MPPTwoVTwoBStep : SynchedMissionObject
    {
        protected override bool OnHit(Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage)
        {
            var bol = attackerAgent.Name;
            reportDamage = false;
            return false;
        }

        protected override void OnTick(float dt)
        {



            base.OnTick(dt);
        }

        protected override void OnInit()
        {
            base.OnInit();
        }

    }
}
