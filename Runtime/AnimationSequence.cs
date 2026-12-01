using DG.Tweening;
using Alchemy.Inspector;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace LazyCoder.AnimationSequencer
{
    [DisallowMultipleComponent]
    public class AnimationSequence : MonoBehaviour
    {
        [Serializable, Flags]
        public enum ActionOnEnable
        {
            Restart = 1 << 1,
            Complete = 1 << 2,
            PlayForward = 1 << 3,
            PlayBackwards = 1 << 4,
        }

        [Serializable, Flags]
        public enum ActionOnDisable
        {
            Kill = 1 << 1,
            Pause = 1 << 2,
        }

        [Title("Steps")]
        [SerializeReference] private AnimationSequenceStep[] _steps = Array.Empty<AnimationSequenceStep>();

        [Title("Settings")]
        [SerializeField] private bool _isAutoKill = true;

        [SerializeField] private ActionOnEnable _actionOnEnable;

        [SerializeField] private ActionOnDisable _actionOnDisable;

        [Min(-1)]
        [HorizontalGroup("LoopSettings")]
        [SerializeField] private int _loopCount;

        [ShowIf(nameof(IsLooping))]
        [HorizontalGroup("LoopSettings")]
        [SerializeField] private LoopType _loopType;

        [HorizontalGroup("Update")]
        [SerializeField] private UpdateType _updateType = UpdateType.Normal;

        // Was an Odin inline button on Update Type; Alchemy has none, so it is a plain toggle.
        [HorizontalGroup("Update"), LabelText("Independent"), LabelWidth(75)]
        [SerializeField] private bool _isIndependentUpdate = false;

        [SerializeField] private float _delay;

        private Sequence _sequence;

        // Inspector condition: Alchemy's ShowIf takes a member name, not an expression.
        private bool IsLooping => _loopCount != 0;

        private RectTransform _rectTransform;

        private Graphic _graphic;

        private Transform _transform;

        private GameObject _gameObject;

        public Transform Transform
        {
            get
            {
                if (_transform == null)
                    _transform = transform;

                return _transform;
            }
        }

        public GameObject GameObject
        {
            get
            {
                if (_gameObject == null)
                    _gameObject = gameObject;

                return _gameObject;
            }
        }

        public RectTransform RectTransform
        {
            get
            {
                if (_rectTransform == null)
                    _rectTransform = GetComponent<RectTransform>();

                return _rectTransform;
            }
        }

        public Graphic Graphic
        {
            get
            {
                if (_graphic == null)
                    _graphic = GetComponent<Graphic>();

                return _graphic;
            }
        }

        public Sequence Sequence
        {
            get
            {
                InitSequence();

                return _sequence;
            }
        }

        public UpdateType UpdateType
        {
            get => _updateType;
            set => _updateType = value;
        }

        public ActionOnEnable OnEnableAction
        {
            get => _actionOnEnable;
            set => _actionOnEnable = value;
        }

        public ActionOnDisable OnDisableAction
        {
            get => _actionOnDisable;
            set => _actionOnDisable = value;
        }

        #region MonoBehaviour

        private void OnDestroy()
        {
            _sequence?.Kill();
        }

        private void OnEnable()
        {
            // Setup each step with context of this sequence
            for (int i = 0; i < _steps.Length; i++)
                _steps[i].Setup(this);

            // If no action flagged on enable, we shouldn't initialize sequence
            if (_actionOnEnable != 0)
                InitSequence();

            if (_actionOnEnable.HasFlag(ActionOnEnable.Complete))
                _sequence?.Complete();

            if (_actionOnEnable.HasFlag(ActionOnEnable.Restart))
                _sequence?.Restart();

            if (_actionOnEnable.HasFlag(ActionOnEnable.PlayForward))
                _sequence?.PlayForward();

            if (_actionOnEnable.HasFlag(ActionOnEnable.PlayBackwards))
                _sequence?.PlayBackwards();
        }

        private void OnDisable()
        {
            if (_actionOnDisable.HasFlag(ActionOnDisable.Pause))
                _sequence?.Pause();

            if (_actionOnDisable.HasFlag(ActionOnDisable.Kill))
                _sequence?.Kill();
        }

        #endregion

        private void InitSequence()
        {
            // Check if sequence exists and is active before early return
            if (_sequence.IsActive())
                return;

            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            for (int i = 0; i < _steps.Length; i++)
            {
                _steps[i].AddToSequence(this);
            }

            _sequence.SetAutoKill(_isAutoKill);

            _sequence.SetLoops(_loopCount, _loopType);

            _sequence.SetDelay(_delay);

            _sequence.SetUpdate(_updateType, _isIndependentUpdate);
        }

        [Button, HorizontalGroup("Preview", -1)]
        public void Play()
        {
            InitSequence();

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                _sequence?.Restart();

                DG.DOTweenEditor.DOTweenEditorPreview.PrepareTweenForPreview(_sequence);
                DG.DOTweenEditor.DOTweenEditorPreview.Start();

                return;
            }
#endif

            _sequence?.Play();
        }

        public void Restart()
        {
            InitSequence();

            _sequence?.Restart();
        }

        [Button, HorizontalGroup("Preview", -1)]
        public void Pause()
        {
            // Do not initialize a new sequence when pausing; only pause if it exists.
            _sequence?.Pause();
        }

        [Button, HorizontalGroup("Preview", -1)]
        public void Stop()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                DG.DOTweenEditor.DOTweenEditorPreview.Stop(true);
#endif

            _sequence?.Kill();
            _sequence = null;
        }
    }
}