using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.UnifiedRayTracing;

public class InteractiveSewing : MonoBehaviour
{
    [System.Serializable]
    public class PointGroup
    {
        public Vector3[] points;
    }

    [SerializeField] PointGroup[] pointPlacements;
    [SerializeField] UIShower UIShower;
    [SerializeField] UIShower BackShower;
    [SerializeField] GameObject clothParent;
    [SerializeField] SewingLine sewingLine;
    public GameObject targetPoint;
    [SerializeField] GameObject[] sewPoints;
    [SerializeField] GameObject cloth;

    private void OnEnable()
    {
        targetPoint=sewPoints[0];
        clothParent.SetActive(true);
        UIShower.shown = false;
        BackShower.shown = false;
        int variant=Random.Range(0, pointPlacements.Length);
        for(int i=0;i<sewPoints.Length;i++)
        {
            sewPoints[i].SetActive(true);
            sewPoints[i].transform.localPosition = pointPlacements[variant].points[i];
        }
            

        sewingLine.Refresh();
    }

    

    void Start()
    {
        sewingLine.Refresh();
    }

    public void Refresh()
    {

        sewingLine.Refresh();
        foreach (GameObject point in sewPoints)
        {
            if (point.activeSelf) { targetPoint= point; return; }
        }
        clothParent.SetActive(false);
        UIShower.shown = true;
        BackShower.shown = true;
        enabled = false;
    }
}