using UnityEngine;
using CommandAbilities.Core;

namespace CommandAbilities.Commands
{
    public class HealCommand : IAbilityCommand
    {
        private readonly float _healAmount;

        public HealCommand(float healAmount)
        {
            _healAmount = healAmount;
        }

        public bool CanExecute(AbilityContext context)
        {
            // Logic to check if caster has enough mana, isn't silenced, etc.
            return context.Caster != null;
        }

        public void Execute(AbilityContext context)
        {
            Debug.Log($"[HealCommand] {context.Caster.name} healed for {_healAmount} HP!");
            // In a real system, you'd interface with your Health component here
        }

        public void Undo(AbilityContext context)
        {
            // Reverse the heal (useful for turn-based tactics games)
            Debug.Log($"[HealCommand] Undo: {_healAmount} HP removed from {context.Caster.name}.");
        }
    }
}