using MultiplayerPlusCommon.Constants;
using MultiplayerPlusCommon.GameModes.Duel.GameObjects;
using MultiplayerPlusCommon.Helpers;
using MultiplayerPlusCommon.NetworkMessages.FromClient;
using MultiplayerPlusCommon.NetworkMessages.FromServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.MountAndBlade;

namespace MultiplayerPlusServer.GameModes.Duel.Extensions
{
    public class DuelPlatform : IHandlerRegister
    {
        public void Register(GameNetwork.NetworkMessageHandlerRegisterer reg)
        {
            reg.Register<SetTwoVTwoDuelPlatform>(SetPlatformAvailability);
        }

        public bool SetPlatformAvailability(NetworkCommunicator networkPeer, SetTwoVTwoDuelPlatform duelPlatform)
        {
            var platformEntity = Mission.Current.Scene.FindEntityWithName(duelPlatform.PlatformName);
            var platform = platformEntity.GetFirstScriptOfType<MPPPlatformTwoVTwo>();

            if (platform != null)
            {
                platform.SetPlatformProperties(
                   isEmpty: duelPlatform.IsEmpty,
                   agentName: duelPlatform.AgentName
                   );
                platform.ModifyPlatformServerandClient();
            }

            return true;
        }
    }
}
