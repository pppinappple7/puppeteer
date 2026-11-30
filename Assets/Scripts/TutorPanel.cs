using EasyPeasyFirstPersonController;
using TMPro;
using UnityEngine;

public class TutorPanel : MonoBehaviour
{
    [SerializeField] CameraView cameraView;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] FirstPersonController FPSCon;
    [SerializeField]TextMeshProUGUI speech;
    [SerializeField]float letterPeriod;
    float letterTimer;
    float skipTimer=1;
    [SerializeField] GameObject skipText;
    [SerializeField]UIShower UIShower;
    [SerializeField] int tutorStage;
    [SerializeField] ShiftManager shiftManager;
    void Start()
    {
        UIShower=GetComponent<UIShower>();
    }

    void Update()
    {
       
        letterTimer += Time.deltaTime;
        if (letterTimer >= letterPeriod)
        {
            letterTimer = 0;
            speech.maxVisibleCharacters++;
        }
        //skipTimer += Time.deltaTime;
        if (skipTimer > 0)
        {
            skipText.SetActive(true);
            if (Input.GetMouseButton(0))
            {
                playerMovement.enabled = true;
                FPSCon.enabled = true;
                UIShower.shown = false;
                cameraView.enabled = true;
            }
        }
    }
    public void UpdateStage(int stage)
    {
        if (shiftManager == null||shiftManager.GetShift() > 1)
            return;
        if ( stage==tutorStage)
        {
            skipText.SetActive(false);
            speech.maxVisibleCharacters = 0;
            //skipTimer = -4;
            Debug.Log(UIShower);
            UIShower.shown=true;
            playerMovement.enabled = false;
            FPSCon.enabled = false;
            cameraView.enabled=false;
        }
    }
}
