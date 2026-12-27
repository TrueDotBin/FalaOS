using FalaOS.FileSystem;
using System;
using System.Collections.Generic;
using System.Text;
using TrueDotBin.CosmosUtils.Logging;

namespace FalaOS.Config
{
    /// <summary>
    /// Keeps track of the system state, and allows saving it to a file.
    /// </summary>
    public static class SystemState
    {
        /// <summary>
        /// Whether FalaOS has created its default files.
        /// </summary>
        public static bool HasCreatedDefaultFiles { get; set; }

        /// <summary>
        /// The amount of times FalaOS has started.
        /// </summary>
        public static int BootCount { get; set; }

        private const string KeyBootCount = "boots";
        private const string KeyDefaultFiles = "createdDefaultFiles";

        /// <summary>
        /// Loads persisted state, keeping defaults if the file is missing.
        /// </summary>
        public static bool Load(string path)
        {
            if (!FileSystemSetup.Success)
                return true;

            if (!File.Exists(path))
                return true;

            try
            {
                var lines = File.ReadAllLines(path, Encodings.Utf8NoBom);

                foreach (var line in lines)
                {
                    if (line.StartsWith('#') || !line.Contains('='))
                        continue;

                    var parts = line.Split('=');

                    if (parts.Length < 2)
                        continue;

                    var key = parts[0].Trim();
                    var value = parts[1].Trim();

                    switch (key)
                    {
                        case KeyDefaultFiles:
                            HasCreatedDefaultFiles = value == "true";
                            break;

                        case KeyBootCount:
                            BootCount = int.Parse(value); // an exception will be thrown anyways
                            break;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// Saves the system state to the specified <paramref name="path"/>.
        /// </summary>
        public static bool Save(string path)
        {
            if (!FileSystemSetup.Success)
                return false;

            try
            {
                var sb = new StringBuilder();

                sb.AppendLine("# FalaOS system state");
                sb.AppendLine("# DO NOT MODIFY THIS FILE!");
                sb.AppendLine();
                sb.AppendLine($"{KeyBootCount}={BootCount}");
                sb.AppendLine($"{KeyDefaultFiles}={(HasCreatedDefaultFiles ? "true" : "false")}");

                File.WriteAllText(path, sb.ToString(), Encodings.Utf8NoBom);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}