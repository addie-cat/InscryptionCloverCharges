using System;
    using System.Reflection;
    using DiskCardGame;
    using HarmonyLib;

    namespace CloverCharges
    {
        /// <summary>
        /// Initializes the extra-use allowance once per card-choice node.
        /// </summary>
        [HarmonyPatch(
            typeof(CardSingleChoicesSequencer),
            nameof(CardSingleChoicesSequencer.CardSelectionSequence),
            new[] { typeof(SpecialNodeData) })]
        internal static class CardSelectionSequencePatch
        {
            private static void Prefix(CardSingleChoicesSequencer __instance)
            {
                RerollState.BeginNode(__instance, RerollChallenges.ActiveCount);
            }
        }

        /// <summary>
        /// Preserves the vanilla reroll behavior, but delays Clover cleanup
        /// until all bonus rerolls have been consumed.
        /// </summary>
        [HarmonyPatch(typeof(CardSingleChoicesSequencer), "OnRerollChoices")]
        internal static class OnRerollChoicesPatch
        {
            private static readonly FieldInfo choicesRerolledField = AccessTools.Field(typeof(CardSingleChoicesSequencer), "choicesRerolled");

            private static bool Prefix(CardSingleChoicesSequencer __instance)
            {
                if (!RerollState.HasExtraUsesRemaining(__instance))
                {
                    return true;
                }

                if (choicesRerolledField == null)
                {
                    Plugin.Log.LogError("Could not find CardSingleChoicesSequencer.choicesRerolled. Falling back to vanilla reroll behavior.");
                    return true;
                }

                try
                {
                    choicesRerolledField.SetValue(__instance, true);
                }
                catch (Exception ex)
                {
                    Plugin.Log.LogError($"Failed to trigger bonus reroll: {ex}");
                    return true;
                }

                RerollState.ConsumeExtraUse(__instance);

                // Skip vanilla cleanup. The Clover remains available.
                return false;
            }
        }
    }