using LazyCoder.Inspector;
using UnityEngine;

namespace LazyCoder.AnimationSequencer
{
    [System.Serializable]
    public abstract class AnimationSequenceStepTransform : AnimationSequenceStepAction<Transform>
    {
        [ShowIf(nameof(_changeStartValue))]
        [SerializeField] protected Vector3 _valueStart;

        [SerializeField] protected Vector3 _value;
    }
}