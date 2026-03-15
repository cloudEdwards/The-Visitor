using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D playerRb;
    
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 2f;
    [SerializeField] private string[] dialogueLines;
    [SerializeField] private string npcName = "NPC";
    
    private bool playerInRange;
    private bool isInDialogue;
    private bool canShowPrompt = true;  // New flag to control prompt visibility
    private int currentLine;
    private DialogueManager dialogueManager;
    
    private void Start()
    {
        dialogueManager = DialogueManager.Instance;
        
        if (playerRb == null)
        {
            Debug.LogError($"NPC {gameObject.name}: Player Rigidbody2D reference not set!");
            enabled = false;
        }
    }
    
    private void Update()
    {
        // Calculate distance using Rigidbody2D position
        float distanceToPlayer = Vector2.Distance(transform.position, playerRb.position);
        
        // Check if player is in range
        bool wasInRange = playerInRange;
        playerInRange = distanceToPlayer <= interactionRadius;
        
        // Handle entering/leaving the interaction zone
        if (playerInRange != wasInRange)
        {
            if (playerInRange)
            {
                // Only show prompt if we're allowed to
                if (canShowPrompt)
                {
                    dialogueManager.ShowInteractionPrompt();
                }
            }
            else
            {
                dialogueManager.HideInteractionPrompt();
                if (isInDialogue)
                {
                    EndDialogue();
                }
                // Reset the prompt flag when player leaves the zone
                canShowPrompt = true;
            }
        }
        
        // Handle interaction input
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!isInDialogue)
            {
                StartDialogue();
            }
            else if (currentLine < dialogueLines.Length - 1)
            {
                DisplayNextLine();
            }
            else
            {
                EndDialogue();
                // Prevent prompt from showing until player leaves and re-enters
                canShowPrompt = false;
            }
        }
    }
    
    private void StartDialogue()
    {
        isInDialogue = true;
        currentLine = 0;
        dialogueManager.ShowDialogue(npcName, dialogueLines[currentLine]);
        dialogueManager.HideInteractionPrompt();
    }
    
    private void DisplayNextLine()
    {
        currentLine++;
        dialogueManager.ShowDialogue(npcName, dialogueLines[currentLine]);
    }
    
    private void EndDialogue()
    {
        isInDialogue = false;
        currentLine = 0;
        dialogueManager.HideDialogue();
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
        
        if (playerRb != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, playerRb.position);
        }
    }
}