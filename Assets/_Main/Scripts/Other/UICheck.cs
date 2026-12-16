using UnityEngine;

public class UICheck : MonoBehaviour
{
    [SerializeField] private float uiRange;
    private CanvasGroup canvasGroup;
    private GameObject player;
    private bool isCloseEnough;

    void Awake()
    {
        player = GameObject.Find("Player");
        canvasGroup = GetComponent<CanvasGroup>();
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
    }
}
