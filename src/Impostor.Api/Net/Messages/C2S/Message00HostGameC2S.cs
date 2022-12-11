using System;
using Impostor.Api.Innersloth;

namespace Impostor.Api.Net.Messages.C2S
{
    public static class Message00HostGameC2S
    {
        public static void Serialize(IMessageWriter writer, GameOptionsData gameOptionsData)
        {
            writer.StartMessage(MessageFlags.HostGame);
            gameOptionsData.Serialize(writer);
            writer.Write(int.MaxValue); // crossplayFlags
            writer.EndMessage();
        }

        /// <summary>
        ///     Deserialize a packet.
        /// </summary>
        /// <param name="reader"><see cref="IMessageReader" /> with <see cref="IMessageReader.Tag" /> 0.</param>
        /// <returns>Deserialized <see cref="GameOptionsData" />.</returns>
        public static GameOptionsData Deserialize(IMessageReader reader)
        {
            var gameOptionsData = GameOptionsData.DeserializeCreate(reader);
            reader.ReadInt32(); // crossplayFlags, not used yet

            var filterCount = reader.ReadPackedInt32();
            for (var i=0; i < filterCount; i++) {
                string filter = reader.ReadString();
                gameOptionsData.FilterOptions.Add(filter);
            }

            return gameOptionsData;
        }
    }
}
