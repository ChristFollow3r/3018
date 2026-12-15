using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class NPC_Brain : MonoBehaviour
{
    [SerializeField] private string[] dialogue;
    [SerializeField] private PlayerController controller;
    [SerializeField] private float interctDistance = 6f;
    public UnityEvent onInteraction;
    private Animator animator;
    private TextMeshProUGUI npcText;
    private CanvasGroup canvasGroup;
    int currentLine = 0;
    bool isTalking = false;
    #region Unity events
    void Awake()
    {
        animator = GetComponent<Animator>();
        npcText = GetComponentInChildren<TextMeshProUGUI>();
        canvasGroup = GetComponentInChildren<CanvasGroup>();
    }

    void Start()
    {
        for (int i = 0; i < dialogue.Length; i++)
        {
            Debug.Log(dialogue[i]);
        }
    }
    void Update()
    {
        bool isCloseEnough = Vector3.Distance(transform.position, controller.transform.position) <= interctDistance;

        EnableUI(isCloseEnough);
        if (controller.input.Player.Interact.IsPressed() && !isTalking && isCloseEnough)
        {
            onInteraction.Invoke();
            isTalking = true;
        }
    }

    void LateUpdate()
    {
        RotateNPC();
    }
    #endregion

    #region Dialogue
    public void Talk()
    {
        animator.SetTrigger("isTalking");
        if (currentLine < dialogue.Length)
        {
            npcText.text = dialogue[currentLine];
            currentLine++;
        }
        StartCoroutine(Wait());    
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(2);
        isTalking = false;
    }

    private void EnableUI(bool enable)
    {
        canvasGroup.alpha = enable == true ? 1 : 0;
    }
    #endregion

    void RotateNPC()
    {
        Vector3 direction = transform.position - controller.transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(-direction);
    }
}
