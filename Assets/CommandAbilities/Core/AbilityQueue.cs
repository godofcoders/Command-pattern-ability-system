using System.Collections.Generic;
using UnityEngine;

namespace CommandAbilities.Core
{
    public class AbilityQueue
    {
        private readonly Queue<IAbilityCommand> _commandQueue = new Queue<IAbilityCommand>();
        // Stack used specifically to remember history for an Undo system
        private readonly Stack<IAbilityCommand> _commandHistory = new Stack<IAbilityCommand>(); 

        private AbilityContext _currentContext;

        public void SetContext(AbilityContext context)
        {
            _currentContext = context;
        }

        public void EnqueueCommand(IAbilityCommand command)
        {
            _commandQueue.Enqueue(command);
        }

        public void ProcessNextCommand()
        {
            if (_commandQueue.Count > 0)
            {
                IAbilityCommand command = _commandQueue.Dequeue();
                
                if (command.CanExecute(_currentContext))
                {
                    command.Execute(_currentContext);
                    _commandHistory.Push(command); // Save it in case we want to undo later
                }
                else
                {
                    Debug.LogWarning("Command execution failed: Conditions not met.");
                }
            }
        }

        public void UndoLastCommand()
        {
            if (_commandHistory.Count > 0)
            {
                IAbilityCommand command = _commandHistory.Pop();
                command.Undo(_currentContext);
            }
        }
    }
}