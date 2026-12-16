using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.AI;

[System.Serializable]
public class DialogueSet
{
    public string[] lines;
    public UnityEvent onFinished;
}

public class NPC_Brain : MonoBehaviour
{
    [SerializeField] private DialogueSet[] dialogues;
    [SerializeField] private PlayerController controller;
    [SerializeField] private float interctDistance = 6f;
    [SerializeField] private float stopDistance = 2f;
    public UnityEvent onInteraction;
    public UnityEvent onActionFinished;
    public UnityEvent onDialogueFinished;
    private Animator animator;
    private TextMeshProUGUI npcText;
    private CanvasGroup canvasGroup;
    private NavMeshAgent agent;
    private bool isWalking = false;
    int currentDialogue = 0;
    int currentLine = 0;
    bool isTalking = false;
    bool isCloseEnough;
    #region Unity events
    void Awake()
    {
        animator = GetComponent<Animator>();
        npcText = GetComponentInChildren<TextMeshProUGUI>();
        canvasGroup = GetComponentInChildren<CanvasGroup>();
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = stopDistance;
    }
    void Update()
    {
        isCloseEnough = Vector3.Distance(transform.position, controller.transform.position) <= interctDistance;
        Debug.Log($"vel: {agent.velocity.magnitude:F2} | remaining: {agent.remainingDistance:F2} | isWalking: {isWalking}");// TEMP

        EnableUI(isCloseEnough && !isWalking);
        if (controller.input.Player.Interact.WasPressedThisFrame() && !isTalking && isCloseEnough)
        {
            onInteraction.Invoke();
            isTalking = true;
        }
            
        animator.SetFloat("velocity", agent.velocity.magnitude);

        if (isWalking)
        {
            if (!agent.pathPending && agent.remainingDistance <= stopDistance)
            {
                isWalking = false;
                //agent.velocity = Vector3.zero;
                agent.ResetPath();
                onActionFinished.Invoke();
            }
            return;
        }


    }

    void LateUpdate()
    {
        if (isWalking) return;
        if (!isCloseEnough) return;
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
            currentLine++; // Maybe add change dialogue after this idk
            if (currentLine == lines.Length - 1)
            {
                dialogues[currentDialogue].onFinished.Invoke();
            }
        }
        StartCoroutine(Wait());    
    }

    public void ChangeDialogue()
    {
        if (currentDialogue < dialogues.Length - 1)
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
