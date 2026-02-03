#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

[CustomEditor(typeof(CustomButton), true)]
[CanEditMultipleObjects]
public class CustomButtonEditor : ButtonEditor
{
    private SerializedProperty _soundSettingsProp;
    private SerializedProperty _animationSettingsProp;
    private SerializedProperty _onPointerDownEventProp;
    private SerializedProperty _onPointerUpEventProp;
    
    protected override void OnEnable()
    {
        base.OnEnable();
        
        _soundSettingsProp = serializedObject.FindProperty("soundSettings");
        _animationSettingsProp = serializedObject.FindProperty("animationSettings");
        _onPointerDownEventProp = serializedObject.FindProperty("onPointerDownEvent");
        _onPointerUpEventProp = serializedObject.FindProperty("onPointerUpEvent");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Custom Button Settings", EditorStyles.boldLabel);
        serializedObject.Update();
        
        EditorGUILayout.PropertyField(_soundSettingsProp, new GUIContent("Sound Settings"), true);
        EditorGUILayout.PropertyField(_animationSettingsProp, new GUIContent("Animation Settings"), true);
        EditorGUILayout.PropertyField(_onPointerDownEventProp);
        EditorGUILayout.PropertyField(_onPointerUpEventProp);
        
        serializedObject.ApplyModifiedProperties();
    }
}
#endif