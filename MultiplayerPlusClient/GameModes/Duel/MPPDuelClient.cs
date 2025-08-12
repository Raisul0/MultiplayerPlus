using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.MissionRepresentatives;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Engine;
using MultiplayerPlusCommon.GameModes.Duel.GameObjects;
using TaleWorlds.Library;
using MultiplayerPlusCommon.GameModes.Duel;

namespace MultiplayerPlusClient.GameModes.Duel
{
    public class MPPDuelClient : MissionMultiplayerGameModeDuelClient
    {

        public override void OnBehaviorInitialize()
        {
            base.OnBehaviorInitialize();
            base.MissionNetworkComponent.OnMyClientSynchronized += InitTwoVTwo;
        }

        public override void OnRemoveBehavior()
        {
            base.OnRemoveBehavior();
            base.MissionNetworkComponent.OnMyClientSynchronized -= InitTwoVTwo;
        }
        public void InitTwoVTwo()
        {
            IEnumerable<GameEntity> twoVTwoASteps = Mission.Scene.FindEntitiesWithTag("mpp_platform_two_v_two");
            foreach (var item in twoVTwoASteps)
            {
                item.CreateAndAddScriptComponent("MPPPlatformTwoVTwo");
                item.SetFactorColor(Colors.Red.ToUnsignedInteger());
            }
        }
    }
}
