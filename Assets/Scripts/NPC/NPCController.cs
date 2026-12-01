using UnityEngine;

public class NPCController : MonoBehaviour {
    public enum NPCState {   //all possible states for the NPC
        Idle,
        Available,
        Talking,
        Completed
    }

    // reference to the NPCs dialogue data
    [SerializeField] private NPCData npcData;


    // tracks the NPCs current state
    //property allows other scripts to read it but not change it
    public NPCState CurrentState { 
        get; private set; 
    }
        = NPCState.Idle;

    private void Start()
    {
        CurrentState = NPCState.Available;
    }


    //function called for when the player interacts with the NPC
    public void Interact()   {

        //check if npc is available to interact with
        if (CurrentState != NPCState.Available)
            return;

        //check if dialogue data is assigned
        if (npcData == null)
        {
            Debug.LogError("NPC dialogue data is missing!");
            return;
        }

        // tell dialogue manager to start the convo with the npc 
        DialogueManager.Instance.StartConversation(this, npcData);
    }

    public void BeginTalking() {
        if (CurrentState == NPCState.Available)
            CurrentState = NPCState.Talking;
    }
     
    public void FinishConversation(){
        if (CurrentState == NPCState.Talking)
            CurrentState = NPCState.Available;
    }
}
