namespace CommandAbilities.Core
{
    public interface IAbilityCommand
    {
        // For the portfolio, it's great to show you check conditions BEFORE executing
        bool CanExecute(AbilityContext context);
        void Execute(AbilityContext context);

        // Optional: Only needed if you are building a turn-based game or a rewind system
        void Undo(AbilityContext context);
    }
}