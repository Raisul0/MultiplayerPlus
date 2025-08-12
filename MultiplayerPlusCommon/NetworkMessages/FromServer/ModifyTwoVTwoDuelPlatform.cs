using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.MountAndBlade;

namespace MultiplayerPlusCommon.NetworkMessages.FromServer
{
    [DefineGameNetworkMessageTypeForMod(GameNetworkMessageSendType.FromServer)]
    public sealed class ModifyTwoVTwoDuelPlatform : GameNetworkMessage
    {
        public string PlatformName { get; private set; }
        public uint NewColor { get; private set; }
        public bool IsEmpty {  get; private set; }
        public string AgentName { get; private set; }

        public ModifyTwoVTwoDuelPlatform(string platformName, uint newColor, bool isEmpty, string agentName)
        {
            PlatformName = platformName;
            NewColor = newColor;
            IsEmpty = isEmpty;
            AgentName = agentName;
        }

        public ModifyTwoVTwoDuelPlatform()
        {
        }

        protected override bool OnRead()
        {
            bool bufferReadValid = true;
            PlatformName = ReadStringFromPacket(ref bufferReadValid);
            NewColor = ReadUintFromPacket(CompressionBasic.ColorCompressionInfo, ref bufferReadValid);
            IsEmpty = ReadBoolFromPacket(ref bufferReadValid);
            AgentName = ReadStringFromPacket(ref bufferReadValid);
            return bufferReadValid;
        }

        protected override void OnWrite()
        {
            WriteStringToPacket(PlatformName);
            WriteUintToPacket(NewColor, CompressionBasic.ColorCompressionInfo);
            WriteBoolToPacket(IsEmpty);
            WriteStringToPacket(AgentName);
        }

        protected override MultiplayerMessageFilter OnGetLogFilter()
        {
            return MultiplayerMessageFilter.None;
        }

        protected override string OnGetLogFormat()
        {
            return "FromServer.ModifyTwoVTwoDuelPlatform Platform Name: " + PlatformName +" New Color : " + NewColor.ToString() + " Is Empty : " + IsEmpty.ToString();
        }
    }
}
