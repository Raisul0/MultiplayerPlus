using MultiplayerPlusCommon.GameModes.Duel.GameObjects;
using MultiplayerPlusCommon.Helpers;
using MultiplayerPlusCommon.NetworkMessages.FromServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace MultiplayerPlusClient.GameModes.Duel.Extensions
{
    public class DuelPlatform : IHandlerRegister
    {
        public void Register(GameNetwork.NetworkMessageHandlerRegisterer reg)
        {
            reg.Register<ModifyTwoVTwoDuelPlatform>(ModifyPlatformPrefab);
        }

        public void ModifyPlatformPrefab(ModifyTwoVTwoDuelPlatform duelPlatform)
        {
            var platformEntity = Mission.Current.Scene.FindEntityWithName(duelPlatform.PlatformName);
            platformEntity.SetFactorColor(duelPlatform.NewColor);
            var platform = platformEntity.GetFirstScriptOfType<MPPPlatformTwoVTwo>();
            if (platform != null)
            {
                platform.SetPlatformProperties(
                 isEmpty: duelPlatform.IsEmpty,
                 agentName: duelPlatform.AgentName
                 );
            }
        }
    }
}
