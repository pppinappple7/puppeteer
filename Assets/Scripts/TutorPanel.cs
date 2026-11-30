using UnityEngine;

public class TutorPanel : MonoBehaviour
{
    UIShower UIShower;
    [SerializeField] int tutorStage;
    [SerializeField] ShiftManager shiftManager;
    void Start()
    {
        UIShower=GetComponent<UIShower>();
    }

    void Update()
    {
        
    }
    public void UpdateStage(int stage)
    {
        if (shiftManager != null||shiftManager.GetShift() > 1)
            return;
        if ( stage==tutorStage)
        {
            gameObject.SetActive(true);
        }
    }
}
