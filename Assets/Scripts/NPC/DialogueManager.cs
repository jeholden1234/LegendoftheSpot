
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    // Allows other scripts to access the DialogueManager.
    public static DialogueManager Instance { get; private set; }

    // These five fields will appear in the Unity Inspector.
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text npcNameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private Button choiceButtonPrefab;

    // Tracks the NPC and dialogue currently being used.
    private NPCController activeNPC;
    private NPCData activeData;
    private int currentNodeIndex;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // Hide dialogue until the player interacts.
        dialoguePanel.SetActive(false);
    }

    // Starts a conversation with an NPC.
    public void StartConversation(NPCController npc, NPCData data)
    {
        if (data == null || data.dialogueNodes == null ||
            data.dialogueNodes.Count == 0)
        {
            Debug.LogError("NPC has no dialogue!");
            return;
        }

        activeNPC = npc;
        activeData = data;
        currentNodeIndex = 0;

        npc.BeginTalking();

        dialoguePanel.SetActive(true);
        DisplayNode();
    }

    // Displays the current dialogue and its choices.
    private void DisplayNode()
    {
        DialogueNode node = activeData.dialogueNodes[currentNodeIndex];

        npcNameText.text = activeData.npcName;
        dialogueText.text = node.dialogueText;

        // Remove buttons from the previous dialogue.
        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }

        // Add a finish button if there are no more choices.
        if (node.choices == null || node.choices.Count == 0)
        {
            CreateButton("Finish Conversation", -1);
            return;
        }

        // Create a button for each dialogue choice.
        foreach (DialogueChoice choice in node.choices)
        {
            CreateButton(choice.choiceText, choice.nextNodeIndex);
        }
    }

    // Creates a button and assigns its next dialogue node.
    private void CreateButton(string buttonText, int nextIndex)
    {
        Button button = Instantiate(choiceButtonPrefab, choicesContainer);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();

        if (label != null)
        {
            label.text = buttonText;
        }

        int selectedIndex = nextIndex;

        button.onClick.AddListener(
            () => SelectChoice(selectedIndex));
    }

    // Handles the player's selected response.
    private void SelectChoice(int nextIndex)
    {
        if (nextIndex < 0)
        {
            EndConversation();
            return;
        }

        if (nextIndex >= activeData.dialogueNodes.Count)
        {
            Debug.LogError("Invalid dialogue node index!");
            EndConversation();
            return;
        }

        currentNodeIndex = nextIndex;
        DisplayNode();
    }

    // Ends the conversation.
    private void EndConversation()
    {
        if (activeNPC != null)
        {
            activeNPC.FinishConversation();
        }

        dialoguePanel.SetActive(false);

        activeNPC = null;
        activeData = null;
    }
}
