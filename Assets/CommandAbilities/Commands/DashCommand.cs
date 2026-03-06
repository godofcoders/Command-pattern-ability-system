using UnityEngine;
using CommandAbilities.Core;

namespace CommandAbilities.Commands
{
    public class DashCommand : IAbilityCommand
    {
        private readonly float _dashForce;

        public DashCommand(float dashForce)
        {
            _dashForce = dashForce;
        }

        public bool CanExecute(AbilityContext context)
        {
            // Now checking for the 2D physics component
            return context.Caster.TryGetComponent<Rigidbody2D>(out _);
        }

        public void Execute(AbilityContext context)
        {
            if (context.Caster.TryGetComponent<Rigidbody2D>(out var rb2d))
            {
                // Applying force along the right axis (standard 2D facing direction)
                rb2d.AddForce(context.Caster.transform.right * _dashForce, ForceMode2D.Impulse);
                Debug.Log($"[DashCommand] {context.Caster.name} dashed horizontally!");
            }
        }

        public void Undo(AbilityContext context)
        {
            // Empty for real-time dashing
        }
    }
}