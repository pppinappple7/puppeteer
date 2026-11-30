using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Customer : MonoBehaviour
{
    public TextMeshProUGUI orderText;
    [SerializeField] UnityEvent SpeechSound;
    [System.NonSerialized]public ShiftManager ShiftManager;
    [SerializeField, Range(0f, 1f)] float requiredPercent;

    [System.Serializable]
    public class Requirement
    {
        public string objName;
        public bool clothes;
    }

    [System.Serializable]
    public class ColorRequirement : Requirement
    {
        public Color color;
    }

    [System.Serializable]
    public class MeshRequirement : Requirement
    {
        public Mesh mesh;
    }

    [SerializeField] ColorRequirement[] colorRequirements;
    [SerializeField] MeshRequirement[] meshRequirements;
    [System.NonSerialized] public GameObject doll;
    [System.NonSerialized] public Inventory inventory;

    [System.NonSerialized] public int payment;
    [System.NonSerialized] int goods;

    bool over;
    bool good;
    bool gotDolled;
    bool taken;

    SpriteRenderer spriteRenderer;
    UIShower selfUI;

    UIShower uiShower;
    [SerializeField] float letterPeriod = 0.1f;
    float speechTimer;
    [SerializeField] TextMeshProUGUI Speech;

    [System.NonSerialized] public int curentText;
    [System.NonSerialized] public bool shown;

    [SerializeField] string[] order;
    [SerializeField] string[] gratitude;
    [SerializeField] string[] neutral;

    void Start()
    {
        

        uiShower =GameObject.Find("Combiner").GetComponent<UIShower>();
        shown = true;
        taken = false;

        spriteRenderer = GetComponent<SpriteRenderer>();
        selfUI = GetComponent<UIShower>();

        if (spriteRenderer != null)
            spriteRenderer.color = new Color(100f, 100f, 100f, 0f);

        if (Speech != null)
        {
            Speech.maxVisibleCharacters = 0;
            Speech.text = GetLine(order, 0);
        }
        

    }
    void Update()
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;

            if (shown)
            {
                color.a = Mathf.MoveTowards(color.a, 1f, 5f * Time.deltaTime);

                if (selfUI != null)
                    selfUI.shown = true;

                speechTimer += Time.deltaTime;
                if (Speech != null && letterPeriod > 0f && speechTimer > letterPeriod)
                {
                    Speech.maxVisibleCharacters++;
                    speechTimer = 0f;
                }
            }
            else
            {
                if (Speech != null)
                    Speech.text = "";

                curentText = 0;

                if (selfUI != null)
                    selfUI.shown = false;

                color.a = Mathf.MoveTowards(color.a, 0f, 5f * Time.deltaTime);
            }

            spriteRenderer.color = color;
        }

        if ((!taken || gotDolled) && shown && uiShower != null)
            uiShower.shown = false;

        if (over)
        {
            shown = false;
            if (spriteRenderer == null || spriteRenderer.color.a <= 0f)
                Destroy(gameObject);
        }

        if (doll != null)
            doll.SetActive(uiShower != null && uiShower.shown);

        if (over && spriteRenderer.color.a <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Next()
    {
        curentText++;

        if (Speech != null)
            Speech.maxVisibleCharacters = 0;
        SpeechSound?.Invoke();
        if (!taken)
        {
            if (order == null || curentText >= order.Length)
            {
                orderText.text = "";
                foreach (string s in order)
                {
                    orderText.text += "- " + s + "\n" + "\n";
                }
                taken = true;
                shown = false;
                if (Speech != null)
                    Speech.text = "";
                return;
            }

            if (Speech != null)
                Speech.text = order[curentText];
        }
        else if (gotDolled)
        {
            shown = true;
            string[] reaction = good ? gratitude : neutral;

            if (reaction == null || curentText >= reaction.Length)
            {
                orderText.text = "---";
                over = true;
                shown = false;
                ShiftManager.customersServed++;
                return;
            }

            if (Speech != null)
                Speech.text = reaction[curentText];
        }
    }

    public void GetDolled()
    {
        Debug.Log("GET DOLLED: Started");

        if (gotDolled)
        {
            Debug.Log("GET DOLLED: Already completed");
            return;
        }

        if (inventory == null)
        {
            Debug.LogError("GET DOLLED: Inventory is NULL");
            return;
        }

        if (inventory.moneyCounter == null)
        {
            Debug.LogError("GET DOLLED: MoneyCounter is NULL");
            return;
        }

        if (doll == null)
        {
            Debug.LogError("GET DOLLED: Doll is NULL");
            return;
        }

        Debug.Log("GET DOLLED: Starting evaluation");

        DollEvaluationResult result = DollEvaluator.Evaluate(
            doll,
            colorRequirements,
            meshRequirements,
            requiredPercent);

        Debug.Log("GET DOLLED: Evaluation IsValid = " + result.IsValid);

        if (!result.IsValid)
        {
            Debug.LogError("GET DOLLED: " + result.Error);
            return;
        }

        int reward = result.IsGood
            ? (int)(result.Payment * 1.1f)
            : result.Payment;

        int repo = result.IsGood ? 4 : 2;

        long updatedMoney = (long)inventory.money + reward;

        if (updatedMoney > int.MaxValue || updatedMoney < int.MinValue)
        {
            Debug.LogError("GET DOLLED: Money overflow");
            return;
        }

        DollAssembly assembly = doll.GetComponent<DollAssembly>();

        if (assembly == null)
            assembly = doll.GetComponentInChildren<DollAssembly>(true);

        if (assembly == null)
        {
            Debug.LogError("GET DOLLED: DollAssembly not found");
            return;
        }

        Debug.Log("GET DOLLED: Trying to complete assembly");

        if (!assembly.TryCompleteOrder(inventory, out string assemblyError))
        {
            Debug.LogError("GET DOLLED: TryCompleteOrder failed: " + assemblyError);
            return;
        }

        Debug.Log("GET DOLLED: Assembly completed successfully");

        payment = result.Payment;
        goods = result.MatchedRequirements;
        good = result.IsGood;

        inventory.money = (int)updatedMoney;
        inventory.moneyCounter.transform.localScale *= 2f;

        GameObject.Find("Reputation").GetComponent<Reputation>().AddReputation(repo);

        gotDolled = true;
        curentText = 0;
        shown = true;

        string[] reaction = good ? gratitude : neutral;

        if (reaction != null && reaction.Length > 0)
        {
            if (Speech != null)
            {
                Speech.maxVisibleCharacters = 0;
                Speech.text = reaction[0];
            }
        }
        else
        {
            over = true;
            shown = false;
        }

        Debug.Log("GET DOLLED: COMPLETED SUCCESSFULLY");
    }

    string GetLine(string[] lines, int index)
    {
        if (lines == null || index < 0 || index >= lines.Length)
            return "";

        return lines[index];
    }
}
