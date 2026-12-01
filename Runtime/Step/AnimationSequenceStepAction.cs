using DG.Tweening;
using Alchemy.Inspector;
using UnityEngine;

namespace LazyCoder.AnimationSequencer
{
    [System.Serializable]
    public abstract class AnimationSequenceStepAction<T> : AnimationSequenceStep where T : class
    {
        [HorizontalGroup("AddType")]
        [SerializeField] private AddType _addType = AddType.Append;

        [HorizontalGroup("AddType"), LabelWidth(75), Tooltip("In seconds.")]
        [ShowIf(nameof(IsInsert)), Min(0)]
        [SerializeField] private float _insertTime = 0.0f;

        // The SELF / OTHER, Speed Based and Independent toggles were Odin buttons; with Alchemy they are plain toggles.
        [HorizontalGroup("Owner"), LabelText("Self"), LabelWidth(75)]
        [SerializeField] protected bool _isSelf = true;

        [HorizontalGroup("Owner"), HideIf(nameof(_isSelf)), LabelWidth(75), Required]
        [SerializeField] protected T _owner;

        [HorizontalGroup("Duration"), Tooltip("Seconds, or units per second when Speed Based is on.")]
        [SerializeField] protected float _duration = 1.0f;

        [HorizontalGroup("Duration"), LabelText("Speed Based"), LabelWidth(90)]
        [SerializeField] protected bool _isSpeedBased = false;

        [SerializeField] private Ease _ease = Ease.Linear;

        [HorizontalGroup("Update")]
        [SerializeField] protected UpdateType _updateType = UpdateType.Normal;

        [HorizontalGroup("Update"), LabelText("Independent"), LabelWidth(75)]
        [SerializeField] private bool _isIndependentUpdate = false;

        [Min(0), HorizontalGroup("Loop")]
        [SerializeField] private int _loopTime = 0;

        [ShowIf(nameof(IsLooping)), HorizontalGroup("Loop"), LabelWidth(75)]
        [SerializeField] private LoopType _loopType = LoopType.Restart;

        [Group("Value")]
        [SerializeField] protected bool _relative = true;

        [Group("Value")]
        [SerializeField] protected bool _changeStartValue = false;

        // Inspector conditions: Alchemy's ShowIf takes a member name, not an expression.
        private bool IsInsert => _addType == AddType.Insert;
        private bool IsLooping => _loopTime != 0;

        public override string DisplayName =>
            $"{typeof(T).Name} {((_isSelf || _owner == null) ? "(Self)" : _owner.ToString())}: ";

        public override void AddToSequence(AnimationSequence animationSequence)
        {
            if (!Application.isPlaying)
            {
                switch (_addType)
                {
                    case AddType.Append:
                        animationSequence.Sequence.Append(GetResetTween(animationSequence));
                        break;
                    case AddType.Join:
                        animationSequence.Sequence.Join(GetResetTween(animationSequence));
                        break;
                    case AddType.Insert:
                        animationSequence.Sequence.Insert(_insertTime, GetResetTween(animationSequence));
                        break;
                }
            }

            Tween tween = GetTween(animationSequence);

            tween.SetEase(_ease);
            tween.SetUpdate(_updateType, _isIndependentUpdate);
            tween.SetLoops(_loopTime, _loopType);

            switch (_addType)
            {
                case AddType.Append:
                    animationSequence.Sequence.Append(tween);
                    break;
                case AddType.Join:
                    animationSequence.Sequence.Join(tween);
                    break;
                case AddType.Insert:
                    animationSequence.Sequence.Insert(_insertTime, tween);
                    break;
            }
        }

        protected abstract Tween GetTween(AnimationSequence animationSequence);

        protected abstract Tween GetResetTween(AnimationSequence animationSequence);
    }
}