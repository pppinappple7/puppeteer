using UnityEngine;

public class TutorManager : MonoBehaviour
{
    int tutorStage=0;
    void Awake()
    {
        UpdateTutorStage(0);
    }

    void Update()
    {
        
    }
    public void UpdateTutorStage(int stage)
    {
        if(tutorStage == stage)
        {
            foreach (TutorPanel panel in GameObject.FindObjectsByType<TutorPanel>(FindObjectsSortMode.None))
            {
                panel.UpdateStage(stage);
            }
            tutorStage++;
        }
    }
}
