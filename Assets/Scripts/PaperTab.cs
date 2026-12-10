using UnityEngine;
using UnityEngine.UI;

public class PaperTab : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Sprite openSprite;
    [SerializeField] Sprite closedSprite;
    [SerializeField] GameObject contents;
    [SerializeField] PaperTab[] others;
    public bool open;
    void Start()
    {

    }

    void Update()
    {
        if (open)
        {
            contents.SetActive(true);
            if(image != null) 
                image.sprite = openSprite;
        }
        else
        {
            contents.SetActive(false);
            if (image != null)
                image.sprite = closedSprite;
        }
    }
    public void Open()
    {
        foreach (PaperTab tab in others) 
        {
            tab.open = false;
        }
        open = true;
        
    }
}
