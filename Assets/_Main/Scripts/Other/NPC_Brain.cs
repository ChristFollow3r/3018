using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.AI;

[System.Serializable]
public class DialogueSet
{
    public string[] lines;
}

public class NPC_Brain : MonoBehaviour
{
    [SerializeField] private DialogueSet[] dialogues;
    [SerializeField] private PlayerController controller;
    [SerializeField] private float interctDistance = 6f;
    [SerializeField] private float stopDistance = 2f;
    public UnityEvent onInteraction;
    private Animator animator;
    private TextMeshProUGUI npcText;
    private CanvasGroup canvasGroup;
    private NavMeshAgent agent;
    private bool isWalking = false;
    int currentDialogue = 0;
    int currentLine = 0;
    bool isTalking = false;
    #region Unity events
    void Awake()
    {
        animator = GetComponent<Animator>();
        npcText = GetComponentInChildren<TextMeshProUGUI>();
        canvasGroup = GetComponentInChildren<CanvasGroup>();
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        bool isCloseEnough = Vector3.Distance(transform.position, controller.transform.position) <= interctDistance;

        if (isWalking)
        {
            animator.SetFloat("velocity", agent.velocity.magnitude);
            if (!agent.pathPending && agent.remainingDistance <= stopDistance)
            {
                isWalking = false;
            }
            return;
        }

        EnableUI(isCloseEnough);
        if (controller.input.Player.Interact.IsPressed() && !isTalking && isCloseEnough)
        {
            onInteraction.Invoke();
            isTalking = true;
        }

    }

    void LateUpdate()
    {
        if (isWalking) return;
        RotateNPC();
    }
    #endregion

    #region Dialogue
    public void Talk()
    {
        animator.SetTrigger("isTalking");
        string[] lines = dialogues[currentDialogue].lines;
        if (currentLine < lines.Length)
        {
            npcText.text = lines[currentLine];
            currentLine++;
        }
        StartCoroutine(Wait());    
    }

    public void ChangeDialogue()
    {
        if (currentDialogue < dialogues.Length)
        {
            currentDialogue++;
            currentLine = 0;
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(1);
        isTalking = false;
    }

    private void EnableUI(bool enable)
    {
        canvasGroup.alpha = enable == true ? 1 : 0;
    }
    #endregion

    #region Paths
    public void MoveNPC(GameObject target)
    {
        agent.SetDestination(target.transform.position);
        isWalking = true;
    }
    #endregion
    void RotateNPC()
    {
        Vector3 direction = transform.position - controller.transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(-direction);
    }
}
