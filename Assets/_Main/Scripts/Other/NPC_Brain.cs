using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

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
    public UnityEvent onInteraction;
    private Animator animator;
    private TextMeshProUGUI npcText;
    private CanvasGroup canvasGroup;
    int currentDialogue = 0;
    int currentLine = 0;
    bool isTalking = false;
    #region Unity events
    void Awake()
    {
        animator = GetComponent<Animator>();
        npcText = GetComponentInChildren<TextMeshProUGUI>();
        canvasGroup = GetComponentInChildren<CanvasGroup>();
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

    void RotateNPC()
    {
        Vector3 direction = transform.position - controller.transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(-direction);
    }
}
