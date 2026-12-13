using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Customer : MonoBehaviour
{
    public enum Checkables
    {
        None = -1,
        Head = 0,
        Body = 1,
        Arm_Left = 2,
        Arm_Right = 3,
        Leg_Left = 4,
        Leg_Right = 5,
        Top_Colothes = 6,
        Pants = 7,
        Hat = 8,
        Left_Arm_Accesorie = 9,
        Right_Arm_Accesorie = 10
    }

    public enum RequirementType
    {
        ItemId,
        MainColor,
        AccentColor
    }

    [System.Serializable]
    public class EvaluationRequirement
    {
        public Checkables CheckablePart;
        public RequirementType CheckType;
        public string NeededPartID;
        public Color NeededColor = Color.white;
    }

    public TextMeshProUGUI orderText;

    [SerializeField] private UnityEvent SpeechSound;
    [System.NonSerialized] public ShiftManager ShiftManager;

    [SerializeField, Range(0f, 1f)]
    private float requiredPercent;

    [SerializeField]
    private EvaluationRequirement[] requirements;

    [System.NonSerialized] public GameObject doll;
    [System.NonSerialized] public Inventory inventory;

    [System.NonSerialized] public int payment;

    private bool over;
    private bool good;
    private bool gotDolled;
    private bool taken;

    private SpriteRenderer spriteRenderer;
    private UIShower selfUI;
    private UIShower uiShower;

    [SerializeField] private float letterPeriod = 0.1f;

    private float speechTimer;

    [SerializeField] private TextMeshProUGUI Speech;

    [System.NonSerialized] public int curentText;
    [System.NonSerialized] public bool shown;

    [SerializeField] private string[] order;
    [SerializeField] private string[] gratitude;
    [SerializeField] private string[] neutral;

    private void Start()
    {
        GameObject combiner = GameObject.Find("Combiner");

        if (combiner != null)
            uiShower = combiner.GetComponent<UIShower>();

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

    private void Update()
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
            {
                Destroy(gameObject);
                return;
            }
        }

        if (doll != null)
            doll.SetActive(uiShower != null && uiShower.shown);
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
                if (orderText != null)
                {
                    orderText.text = "";

                    if (order != null)
                    {
                        foreach (string line in order)
                            orderText.text += "- " + line + "\n\n";
                    }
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
                if (orderText != null)
                    orderText.text = "---";

                over = true;
                shown = false;

                if (ShiftManager != null)
                    ShiftManager.customersServed++;

                return;
            }

            if (Speech != null)
                Speech.text = reaction[curentText];
        }
    }

    public void GetDolled()
    {
        if (gotDolled ||
            inventory == null ||
            inventory.moneyCounter == null ||
            doll == null)
            return;

        DollEvaluationResult result = DollEvaluator.Evaluate(
            doll,
            requirements,
            requiredPercent
        );

        if (!result.IsValid)
            return;

        long reward = result.IsGood
            ? (long)(result.Payment * 1.1f)
            : result.Payment;

        int reputationPoints = result.IsGood ? 4 : 2;

        long updatedMoney = (long)inventory.money + reward;

        if (updatedMoney > int.MaxValue || updatedMoney < int.MinValue)
            return;

        DollAssembly assembly = doll.GetComponent<DollAssembly>();

        if (assembly == null)
            assembly = doll.GetComponentInChildren<DollAssembly>(true);

        if (assembly == null ||
            !assembly.TryCompleteOrder(inventory, out _))
            return;

        payment = result.Payment;
        good = result.IsGood;

        inventory.money = (int)updatedMoney;
        inventory.moneyCounter.transform.localScale *= 2f;

        GameObject reputationObject = GameObject.Find("Reputation");

        if (reputationObject != null)
        {
            Reputation reputation = reputationObject.GetComponent<Reputation>();

            if (reputation != null)
                reputation.AddReputation(reputationPoints);
        }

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
    }

    private string GetLine(string[] lines, int index)
    {
        if (lines == null || index < 0 || index >= lines.Length)
            return "";

        return lines[index];
    }
}