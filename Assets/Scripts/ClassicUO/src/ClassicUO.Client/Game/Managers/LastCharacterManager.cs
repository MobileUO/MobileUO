// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml;
using ClassicUO.Configuration;
using ClassicUO.Game.Scenes;
using ClassicUO.Resources;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Game.Managers
{
    [JsonSerializable(typeof(LastCharacterInfo))]
    [JsonSerializable(typeof(List<LastCharacterInfo>))]
    sealed partial class LastCharacterJsonContext : JsonSerializerContext { }

    public static class LastCharacterManager
    {
        // MobileUO: resolve the current shard's file and track which file is loaded.
        private static string LastCharacterFile => Path.Combine(CUOEnviroment.ExecutablePath, "Data", "Profiles", "lastcharacter.json");
        private static string _loadedLastCharacterFile;

        private static List<LastCharacterInfo> LastCharacters { get; set; }

        private static string LastCharacterNameOverride { get; set; }

        public static void Load()
        {
            // MobileUO: resolve and track the current shard's last-character file.
            string file = LastCharacterFile;
            LastCharacters = new List<LastCharacterInfo>();

            if (!File.Exists(file))
            {
                ConfigurationResolver.Save(LastCharacters, file, LastCharacterJsonContext.Default.ListLastCharacterInfo);
            }

            LastCharacters = ConfigurationResolver.Load<List<LastCharacterInfo>>(file, LastCharacterJsonContext.Default.ListLastCharacterInfo);

            // safety check
            if (LastCharacters == null)
            {
                LastCharacters = new List<LastCharacterInfo>();
            }

            _loadedLastCharacterFile = file;
        }

        // MobileUO: reload the character list if a different shard is selected.
        private static void EnsureLoaded()
        {
            if (LastCharacters == null || _loadedLastCharacterFile != LastCharacterFile)
            {
                Load();
            }
        }

        public static void Save(string account, string server, string name)
        {
            // MobileUO: ensure the current shard's character data is loaded.
            EnsureLoaded();

            LastCharacterInfo lastChar = LastCharacters.FirstOrDefault(c => c.AccountName.Equals(account) && c.ServerName == server);

            // Check to see if they passed in -lastcharactername but picked another character, clear override then
            if (!string.IsNullOrEmpty(LastCharacterNameOverride) && !LastCharacterNameOverride.Equals(name))
            {
                LastCharacterNameOverride = string.Empty;
            }

            if (lastChar != null)
            {
                lastChar.LastCharacterName = name;
            }
            else
            {
                LastCharacters.Add(new LastCharacterInfo
                {
                    ServerName = server,
                    LastCharacterName = name,
                    AccountName = account
                });
            }

            ConfigurationResolver.Save(LastCharacters, LastCharacterFile, LastCharacterJsonContext.Default.ListLastCharacterInfo);
        }

        public static string GetLastCharacter(string account, string server)
        {
            // MobileUO: reload cached character data when switching shards.
            EnsureLoaded();

            // If they passed in a -lastcharactername param, ignore json value, use that value instead
            if (!string.IsNullOrEmpty(LastCharacterNameOverride))
            {
                return LastCharacterNameOverride;
            }

            LastCharacterInfo lastChar = LastCharacters.FirstOrDefault(c => c.AccountName.Equals(account) && c.ServerName == server);

            return lastChar != null ? lastChar.LastCharacterName : string.Empty;
        }

        public static void OverrideLastCharacter(string name)
        {
            LastCharacterNameOverride = name;
        }
    }

    public class LastCharacterInfo
    {
        public string AccountName { get; set; }
        public string ServerName { get; set; }
        public string LastCharacterName { get; set; }
    }
}