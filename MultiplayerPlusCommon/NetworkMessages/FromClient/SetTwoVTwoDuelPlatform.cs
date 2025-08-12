using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace MultiplayerPlusCommon.NetworkMessages.FromClient
{
    [DefineGameNetworkMessageTypeForMod(GameNetworkMessageSendType.FromClient)]
    public sealed class SetTwoVTwoDuelPlatform : GameNetworkMessage
    {
        public string PlatformName { get; private set; }
        public bool IsEmpty { get; private set; }
        public string AgentName { get; private set; }
        public SetTwoVTwoDuelPlatform() { 
        }

        public SetTwoVTwoDuelPlatform(string platformName, bool isEmpty, string agentName)
        {
            PlatformName = platformName;
            IsEmpty = isEmpty;
            AgentName = agentName;
        }

        protected override MultiplayerMessageFilter OnGetLogFilter()
        {
            return MultiplayerMessageFilter.General;
        }

        protected override string OnGetLogFormat()
        {
            return "Checking";
        }

        protected override bool OnRead()
        {
            bool bufferReadValid = true;
            PlatformName = ReadStringFromPacket(ref bufferReadValid);
            IsEmpty = ReadBoolFromPacket(ref bufferReadValid);
            AgentName = ReadStringFromPacket(ref bufferReadValid);
            return bufferReadValid;
        }

        protected override void OnWrite()
        {
            WriteStringToPacket(PlatformName);
            WriteBoolToPacket(IsEmpty);
            WriteStringToPacket(AgentName);
        }
    }
}
