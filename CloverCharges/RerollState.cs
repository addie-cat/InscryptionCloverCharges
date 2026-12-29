using System;
using System.Runtime.CompilerServices;
using DiskCardGame;

namespace CloverCharges
{
    internal static class RerollState
    {
        private sealed class NodeState
        {
            internal int ExtraUsesRemaining;
        }

        private static readonly ConditionalWeakTable<CardSingleChoicesSequencer, NodeState> states =new ConditionalWeakTable<CardSingleChoicesSequencer, NodeState>();

        /// <summary>Starts a fresh reroll allowance for a card-choice node.</summary>
        internal static void BeginNode(
            CardSingleChoicesSequencer sequencer, int extraUses)
        {
            if (sequencer == null)
            {
                return;
            }

            states.Remove(sequencer);
            states.Add(sequencer, new NodeState
            {
                ExtraUsesRemaining = Math.Max(0, extraUses)
            });
        }

        internal static bool HasExtraUsesRemaining(CardSingleChoicesSequencer sequencer)
        {
            return sequencer != null &&
                   states.TryGetValue(sequencer, out NodeState state) &&
                   state.ExtraUsesRemaining > 0;
        }

        internal static void ConsumeExtraUse(CardSingleChoicesSequencer sequencer)
        {
            if (sequencer != null && states.TryGetValue(sequencer, out NodeState state) && state.ExtraUsesRemaining > 0)
            {
                state.ExtraUsesRemaining--;
            }
        }
    }
}