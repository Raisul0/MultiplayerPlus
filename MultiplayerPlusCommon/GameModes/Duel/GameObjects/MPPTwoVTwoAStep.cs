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
    public class MPPTwoVTwoAStep : UsableMachine
    {
        private MatrixFrame ObjectPosition { get; set; }  
        protected override void OnInit()
        {
            ObjectPosition = base.GameEntity.GetGlobalFrame();
            base.OnInit();
        }
        public override string GetDescriptionText(GameEntity gameEntity = null)
        {
            return "Player 1 Position";
        }

        public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
        {
            TextObject textObject = new TextObject("");
            var agentPosition = Agent.Main.GetWorldFrame();
            if(( Math.Abs(ObjectPosition.origin.x - agentPosition.Origin.X) <= 3 ) && ( Math.Abs(ObjectPosition.origin.y - agentPosition.Origin.Y) <=3))
            {
                textObject = new TextObject("{KEY} Ready", null);
                textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText("L"));
            }
            return textObject;
        }

        public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
        {

            return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
        }

        protected override void OnTick(float dt)
        {
            if (Input.IsKeyPressed(InputKey.L))
            {
                var a = 8;
                var x = Agent.Main.Frame;
            }
        }
    }
}
