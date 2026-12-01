using DG.Tweening;
using Alchemy.Inspector;
using UnityEngine;
using UnityEngine.Events;

namespace LazyCoder.AnimationSequencer
{
    [System.Serializable]
    public class AnimationSequenceStepCallback : AnimationSequenceStep
    {
        [HorizontalGroup("AddType")]
        [SerializeField] private AddType _addType = AddType.Append;

        [HorizontalGroup("AddType"), LabelWidth(75), Tooltip("In seconds.")]
        [ShowIf(nameof(IsInsert)), Min(0)]
        [SerializeField] private float _insertTime = 0.0f;

        [SerializeField] private UnityEvent _callback;

        // Inspector condition: Alchemy's ShowIf takes a member name, not an expression.
        private bool IsInsert => _addType == AddType.Insert;

        public override string DisplayName => "Callback";

        public override void AddToSequence(AnimationSequence animationSequence)
        {
            switch (_addType)
            {
                case AddType.Append:
                    animationSequence.Sequence.AppendCallback(() => { _callback?.Invoke(); });
                    break;

                case AddType.Join:
                    animationSequence.Sequence.JoinCallback(() => { _callback?.Invoke(); });
                    break;

                case AddType.Insert:
                    animationSequence.Sequence.InsertCallback(_insertTime, () => { _callback?.Invoke(); });
                    break;
            }
        }
    }
}