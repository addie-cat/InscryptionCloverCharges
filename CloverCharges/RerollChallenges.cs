using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DiskCardGame;
using InscryptionAPI.Ascension;
using UnityEngine;

namespace CloverCharges
{
    internal static class RerollChallenges
    {
        private static readonly List<AscensionChallenge> challengeIds = new List<AscensionChallenge>();

        internal static void RegisterAll()
        {
            Texture2D icon = LoadCloverIcon();
            Texture2D activeIcon = ChallengeManager.HAPPY_ACTIVATED_SPRITE;

            for (int i = 1; i <= 4; i++)
            {
                string title = $"Bonus Reroll";
                string description = "Gain an additional use of the Clover at each card choice node.";
                var challenge = ChallengeManager.Add(Plugin.PluginGuid, title, description, -5, icon, activeIcon);

                challengeIds.Add(challenge.Challenge.challengeType);
            }

            Plugin.Log.LogInfo($"Registered {challengeIds.Count} Clover reroll challenges.");
        }

        /// <summary>
        /// Loads the custom Clover challenge icon from the assembly's embedded resources.
        /// Matches by suffix so this does not depend on the project's root namespace.
        /// </summary>
        private static Texture2D LoadCloverIcon()
        {
            const string resourceSuffix = "Assets.antichallenge_clover.png";
            var assembly = typeof(Plugin).Assembly;
            string[] matches = assembly.GetManifestResourceNames()
                .Where(name => name.EndsWith(resourceSuffix, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (matches.Length != 1)
            {
                throw new FileNotFoundException(
                    $"Expected exactly one embedded resource ending in '{resourceSuffix}', " +
                    $"but found {matches.Length}. Available resources: " +
                    string.Join(", ", assembly.GetManifestResourceNames()));
            }

            string resourceName = matches[0];
            using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
            {
                if (resourceStream == null)
                {
                    throw new FileNotFoundException($"Embedded resource could not be opened: {resourceName}");
                }

                using (var memoryStream = new MemoryStream())
                {
                    resourceStream.CopyTo(memoryStream);

                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (!ImageConversion.LoadImage(texture, memoryStream.ToArray(), false))
                    {
                        UnityEngine.Object.Destroy(texture);
                        throw new InvalidDataException($"Failed to load embedded texture: {resourceName}");
                    }

                    texture.name = "antichallenge_clover";
                    texture.filterMode = FilterMode.Point;
                    texture.wrapMode = TextureWrapMode.Clamp;
                    return texture;
                }
            }
        }

        /// <summary>
        /// Number of additional rerolls selected for the current run.
        /// The vanilla No Clover challenge always takes precedence.
        /// </summary>
        internal static int ActiveCount
        {
            get
            {
                if (!SaveFile.IsAscension || AscensionSaveData.Data == null)
                {
                    return 0;
                }

                if (AscensionSaveData.Data.ChallengeIsActive(AscensionChallenge.NoClover))
                {
                    return 0;
                }

                return challengeIds.Count(id => AscensionSaveData.Data.ChallengeIsActive(id));
            }
        }
    }
}
