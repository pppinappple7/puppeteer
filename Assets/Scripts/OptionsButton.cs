using UnityEngine;

public class OptionsButton : MonoBehaviour
{
    UIShower uiShower;
    [SerializeField] UIShower backButton;
    void Start()
    {
        uiShower=gameObject.GetComponent<UIShower>();
    }

    // Update is called once per frame
    void Update()
    {
        uiShower.gameObject.SetActive(!backButton.gameObject.activeSelf);
        //uiShower.shown = !backButton.shown;
    }
}
