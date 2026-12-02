using LazyCoder.Inspector.Editor;
using DG.DOTweenEditor;
using UnityEditor;
using UnityEngine;

namespace LazyCoder.AnimationSequencer.Editor
{
    [CustomEditor(typeof(AnimationSequence))]
    public class AnimationSequenceInspector : InspectorEditor
    {
        private void OnEnable()
        {
            EditorApplication.playModeStateChanged += EditorApplication_PlayModeStateChanged;

#if UNITY_2021_1_OR_NEWER
            UnityEditor.SceneManagement.PrefabStage.prefabSaving += PrefabStage_PrefabSaving;
#else
            UnityEditor.Experimental.SceneManagement.PrefabStage.prefabSaving += PrefabStage_PrefabSaving;
#endif
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= EditorApplication_PlayModeStateChanged;

#if UNITY_2021_1_OR_NEWER
            UnityEditor.SceneManagement.PrefabStage.prefabSaving -= PrefabStage_PrefabSaving;
#else
            UnityEditor.Experimental.SceneManagement.PrefabStage.prefabSaving -= PrefabStage_PrefabSaving;
#endif

            DOTweenEditorPreview.Stop(true);
        }

        private void EditorApplication_PlayModeStateChanged(PlayModeStateChange stateChanged)
        {
            DOTweenEditorPreview.Stop(true);
        }

        private void PrefabStage_PrefabSaving(GameObject prefab)
        {
            DOTweenEditorPreview.Stop(true);
        }
    }
}