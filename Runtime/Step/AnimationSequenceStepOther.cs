using DG.Tweening;
using Alchemy.Inspector;
using UnityEngine;

namespace LazyCoder.AnimationSequencer
{
    [System.Serializable]
    public class AnimationSequenceStepOther : AnimationSequenceStep
    {
        [HorizontalGroup("AddType")]
        [SerializeField] private AddType _addType = AddType.Append;

        [HorizontalGroup("AddType"), LabelWidth(75), Tooltip("In seconds.")]
        [ShowIf(nameof(IsInsert)), Min(0)]
        [SerializeField] private float _insertTime = 0.0f;

        [SerializeField] private AnimationSequence _other;

        // Inspector condition: Alchemy's ShowIf takes a member name, not an expression.
        private bool IsInsert => _addType == AddType.Insert;

        public override string DisplayName => "Other Animation Sequence";

        public override void AddToSequence(AnimationSequence animationSequence)
        {
            _other.Stop();

            switch (_addType)
            {
                case AddType.Append:
                    animationSequence.Sequence.Append(_other.Sequence);
                    break;
                case AddType.Join:
                    animationSequence.Sequence.Join(_other.Sequence);
                    break;
                case AddType.Insert:
                    animationSequence.Sequence.Insert(_insertTime, _other.Sequence);
                    break;
            }
        }
    }
}