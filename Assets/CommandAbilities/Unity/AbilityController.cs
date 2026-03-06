using UnityEngine;
using CommandAbilities.Core;
using CommandAbilities.Commands;

namespace CommandAbilities.Unity
{
    // Changed to Rigidbody2D
    [RequireComponent(typeof(Rigidbody2D))]
    public class AbilityController : MonoBehaviour
    {
        private AbilityQueue _abilityQueue;
        private AbilityContext _context;

        private IAbilityCommand _dashCommand;
        private IAbilityCommand _healCommand;

        private void Awake()
        {
            _abilityQueue = new AbilityQueue();
            _context = new AbilityContext(gameObject, null, Vector3.zero);
            _abilityQueue.SetContext(_context);

            _dashCommand = new DashCommand(15f); // 2D force value
            _healCommand = new HealCommand(25f);
        }

        private void Update()
        {
            HandleInput();
            _abilityQueue.ProcessNextCommand();
        }

        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.LeftShift)) _abilityQueue.EnqueueCommand(_dashCommand);
            if (Input.GetKeyDown(KeyCode.Q)) _abilityQueue.EnqueueCommand(_healCommand);
            if (Input.GetKeyDown(KeyCode.Z)) _abilityQueue.UndoLastCommand();
        }
    }
}