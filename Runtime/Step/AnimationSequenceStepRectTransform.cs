using LazyCoder.Inspector;
using UnityEngine;

namespace LazyCoder.AnimationSequencer
{
    [System.Serializable]
    public abstract class AnimationSequenceStepRectTransform : AnimationSequenceStepAction<RectTransform>
    {
        [ShowIf(nameof(_changeStartValue))]
        [SerializeField] protected Vector3 _valueStart;

        [SerializeField] protected Vector3 _value;

        [Group("Value")]
        [SerializeField] protected bool _snapping = false;
    }
}