using UnityEngine;

namespace CommandAbilities.Core
{
    // A struct is passed by value, meaning zero GC allocation when created!
    public struct AbilityContext
    {
        public GameObject Caster;
        public GameObject Target; // Can be null if it's an AoE or self-cast
        public Vector3 TargetPosition;

        public AbilityContext(GameObject caster, GameObject target, Vector3 targetPosition)
        {
            Caster = caster;
            Target = target;
            TargetPosition = targetPosition;
        }
    }
}