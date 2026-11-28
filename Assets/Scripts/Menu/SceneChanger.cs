using EasyTransition;
using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] TransitionSettings transitionSettings;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Transition(string sceneName)
    {
        TransitionManager.Instance().Transition(sceneName, transitionSettings, 0f);
    }
}
