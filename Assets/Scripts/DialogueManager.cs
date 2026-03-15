using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject interactionPrompt;    // UI object showing "Press E to talk"
    [SerializeField] private GameObject dialoguePanel;        // The panel containing dialogue UI
    [SerializeField] private TextMeshProUGUI nameText;       // Text component for NPC name
    [SerializeField] private TextMeshProUGUI dialogueText;   // Text component for dialogue content
    
    // Singleton pattern so NPCs can easily access this manager
    public static DialogueManager Instance { get; private set; }
    
    private void Awake()
    {
        // Set up singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void Start()
    {
        // Ensure UI elements start hidden
        HideInteractionPrompt();
        HideDialogue();
    }
    
    // Methods for controlling the "Press E to talk" prompt
    public void ShowInteractionPrompt()
    {
        interactionPrompt.SetActive(true);
    }
    
    public void HideInteractionPrompt()
    {
        interactionPrompt.SetActive(false);
    }
    
    // Methods for controlling the dialogue panel
    public void ShowDialogue(string npcName, string text)
    {
        dialoguePanel.SetActive(true);
        nameText.text = npcName;
        dialogueText.text = text;
    }
    
    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}