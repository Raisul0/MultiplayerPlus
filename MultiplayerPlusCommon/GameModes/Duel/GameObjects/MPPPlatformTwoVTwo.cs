using MultiplayerPlusCommon.Constants;
using MultiplayerPlusCommon.NetworkMessages.FromClient;
using MultiplayerPlusCommon.NetworkMessages.FromServer;
using NetworkMessages.FromServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace MultiplayerPlusCommon.GameModes.Duel.GameObjects
{
    public class MPPPlatformTwoVTwo : UsableMachine
    {
        private string _entityName { get; set; }
        private bool _isEmpty { get; set; }
        private string _readyAgentName { get; set; }
        private MatrixFrame _platformPosition { get; set; }
        private string _descriptionText { get; set; } = string.Empty;
        public MPPPlatformTwoVTwo()
        {

        }
        public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
        {
            TextObject textObject = new TextObject("");

            if (_isEmpty)
            {
                if (IsAgentCloseToPlatform(Agent.Main))
                {
                    textObject = new TextObject("{KEY} Get Ready", null);
                    textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText("L"));
                }
            }
            else
            {
                if (IsAgentCloseToPlatform(Agent.Main))
                {
                    textObject = new TextObject("{KEY} Not Ready", null);
                    textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText("L"));
                }
            }
            return textObject;
        }
        protected override void OnInit()
        {
            _entityName = base.GameEntity.Name;
            _platformPosition = base.GameEntity.GetGlobalFrame();
            _isEmpty = true;

            if (_entityName.Contains("a1")) _descriptionText = "Team A \nPlayer 1 Position";
            if (_entityName.Contains("a2")) _descriptionText = "Team A \nPlayer 2 Position";
            if (_entityName.Contains("b1")) _descriptionText = "Team B \nPlayer 1 Position";
            if (_entityName.Contains("b2")) _descriptionText = "Team B \nPlayer 2 Position";


            base.OnInit();
        }
        public override string GetDescriptionText(GameEntity gameEntity = null)
        {
            return _descriptionText;
        }

        public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
        {
            return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
        }

        protected override void OnTick(float dt)
        {
            if (GameNetwork.IsClient)
            {
                if(Agent.Main != null)
                {
                    var agent = Agent.Main;
                    if (_isEmpty)
                    {
                        if (IsAgentCloseToPlatform(agent))
                        {
                            SetPlatformProperties(
                                isEmpty: false,
                                agentName: agent.MissionPeer.Name
                                );
                            ModifyPlatformServerandClient();
                        }
                    }
                    else
                    {
                        if (_readyAgentName == agent.MissionPeer.Name)
                        {
                            if (!IsAgentCloseToPlatform(agent))
                            {
                                SetPlatformProperties(
                                    isEmpty: true,
                                    agentName: string.Empty
                                    );
                                ModifyPlatformServerandClient();
                            }
                        }
                    }
                }
                
            }
            base.OnTick(dt);
        }

        protected override bool OnHit(Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage)
        {
            reportDamage = false;
            if (_isEmpty)
            {
                SetPlatformProperties(
                    isEmpty: false,
                    agentName: attackerAgent.MissionPeer.Name
                    );
                ModifyPlatformServerandClient();
            }
            else
            {
                SetPlatformProperties(
                    isEmpty: true,
                    agentName: string.Empty
                    );
                ModifyPlatformServerandClient();
            }
            return false;
        }

        private bool IsAgentCloseToPlatform(Agent agent)
        {
            var agentPosition = agent.GetWorldFrame();
            if ((Math.Abs(_platformPosition.origin.x - agentPosition.Origin.X) <= 1) && (Math.Abs(_platformPosition.origin.y - agentPosition.Origin.Y) <= 1))
            {
                return true;
            }

            return false;
        }

        public void SetPlatformProperties(bool isEmpty,string agentName) 
        { 
            _isEmpty = isEmpty;
            _readyAgentName = agentName;
        }

        public void ModifyPlatformServerandClient()
        {
            if (GameNetwork.IsServer)
            {
                uint newColor = default;
                if(_isEmpty) newColor = Colors.Red.ToUnsignedInteger();
                else newColor = Colors.Green.ToUnsignedInteger();

                GameNetwork.BeginBroadcastModuleEvent();
                GameNetwork.WriteMessage(new ModifyTwoVTwoDuelPlatform(_entityName, newColor, _isEmpty, _readyAgentName));
                GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None);
            }
            else if (GameNetwork.IsClient)
            {
                GameNetwork.BeginModuleEventAsClient();
                GameNetwork.WriteMessage(new SetTwoVTwoDuelPlatform(_entityName, _isEmpty, _readyAgentName));
                GameNetwork.EndModuleEventAsClient();
            }
        }
    }
}
