using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPickUp : MonoBehaviour
{
    [SerializeField] private ItemDefinition item;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI pickUpName;
    [SerializeField] private float uiRange;
    [SerializeField] private GameObject aura;
    private CanvasGroup canvasGroup;
    private GameObject player;
    private bool isCloseEnough;

    void Awake()
    {
        player = GameObject.Find("Player");
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        icon.sprite = item.icon;
        pickUpName.text = item.id;
        
    }

    void Update()
    {
        isCloseEnough = Vector3.Distance(transform.position, player.transform.position) <= uiRange;
        EnableVisualFeedback(isCloseEnough);
    }

    void LateUpdate()
    {
        Vector3 direction = transform.position - player.transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void EnableVisualFeedback(bool enable)
    {
        canvasGroup.alpha = enable == true ? 1 : 0;
        aura.gameObject.SetActive(enable);

    }

}
