using System.Collections.Generic;
using System.IO;
using Impostor.Api.Net.Messages;

namespace Impostor.Api.Innersloth
{
    public class GameOptionsData
    {
        /// <summary>
        ///     The latest major version of the game client.
        /// </summary>
        public const int LatestVersion = 7;

        /// <summary>
        ///     Gets or sets host's version of the game.
        /// </summary>
        public byte Version { get; set; } = LatestVersion;

        /// <summary>
        ///     Gets or sets the game options of this game.
        /// </summary>
        public IGameOptions CurrentGameOptions { get; set; } = new NormalGameOptions();

        public HashSet<string> FilterOptions { get; set; } = new HashSet<string>();

        /// <summary>
        ///     Deserialize a packet/message to a new GameOptionsData object.
        /// </summary>
        /// <param name="reader">Message reader object containing the raw message.</param>
        /// <returns>GameOptionsData object.</returns>
        public static GameOptionsData DeserializeCreate(IMessageReader reader)
        {
            var options = new GameOptionsData();
            options.Deserialize(reader);
            return options;
        }

        /// <summary>
        ///     Serializes this instance of GameOptionsData object to a specified BinaryWriter.
        /// </summary>
        /// <param name="writer">The stream to write the message to.</param>
        /// <param name="version">The version of the game.</param>
        public void Serialize(BinaryWriter writer, byte version = LatestVersion)
        {
            throw new ImpostorException("Not implemented."); // TODO
            /*
            writer.Write((byte)version);
            writer.Write((byte)MaxPlayers);
            writer.Write((uint)Keywords);
            writer.Write((byte)Map);
            writer.Write((float)PlayerSpeedMod);
            writer.Write((float)CrewLightMod);
            writer.Write((float)ImpostorLightMod);
            writer.Write((float)KillCooldown);
            writer.Write((byte)NumCommonTasks);
            writer.Write((byte)NumLongTasks);
            writer.Write((byte)NumShortTasks);
            writer.Write((int)NumEmergencyMeetings);
            writer.Write((byte)NumImpostors);
            writer.Write((byte)KillDistance);
            writer.Write((uint)DiscussionTime);
            writer.Write((uint)VotingTime);
            writer.Write((bool)IsDefaults);

            if (version >= 2)
            {
                writer.Write((byte)EmergencyCooldown);
            }

            if (version >= 3)
            {
                writer.Write((bool)ConfirmImpostor);
                writer.Write((bool)VisualTasks);
            }

            if (version >= 4)
            {
                writer.Write((bool)AnonymousVotes);
                writer.Write((byte)TaskBarUpdate);
            }

            if (version == 5 || version == 6)
            {
                RoleOptions.Serialize(writer);
            }

            if (version >= 7)
            {
                // Deserialize RoleOptionCollection
            }


            if (version > 7)
            {
                throw new ImpostorException($"Unknown GameOptionsData version {Version}.");
            }
            */
        }

        public void Serialize(IMessageWriter writer)
        {
            using var memory = new MemoryStream();
            using var writerBin = new BinaryWriter(memory);
            Serialize(writerBin);
            writer.WriteBytesAndSize(memory.ToArray());
        }

        /// <summary>
        ///     Deserialize a MessageReader to GameOptionsData.
        /// </summary>
        /// <param name="reader">Reader containing the packet.</param>
        public void Deserialize(IMessageReader reader)
        {
            var size = reader.ReadPackedUInt32();
            var endPosition = reader.Position + size;

            Version = reader.ReadByte();

            if (Version < 7)
            {
                throw new ImpostorException($"Unsupported GameOptionsData version {Version}.");
            }

            var message = reader.ReadMessage();

            var gamemode = message.ReadByte();

            switch (gamemode)
            {
                case 1:
                // Default
                    CurrentGameOptions = new NormalGameOptions();
                    break;
                case 2:
                    // Hide and Seek
                    CurrentGameOptions = new HideNSeekGameOptions();
                    break;
            }

            CurrentGameOptions.Deserialize(message, Version);

            if (reader.Position != endPosition)
            {
                throw new ImpostorException($"GameOptionsData not serialized properly, expected position {endPosition}, got {reader.Position}");
            }
        }
    }
}
