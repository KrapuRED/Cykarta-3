using System;
using UnityEngine;

public class TransitionHelper : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private string transitionName;
    [SerializeField] private bool autoTransition;

    private void Start()
    {
        if (autoTransition)
        {
            Debug.Log($"[{name}] Auto Transition");
            DoTransition();
        }
    }

    public void DoTransition() => TransitionManager.Instance.TransitionToScene(sceneName, transitionName);
    
    public void DoTransitionDirect(string _sceneName) =>  TransitionManager.Instance.TransitionToScene(_sceneName, transitionName);

    public void DoTransitionDirectToStory(int level, DialogueType dialogueType) => TransitionManager.Instance.TransitionToStoryScene(level, dialogueType, transitionName);
}
