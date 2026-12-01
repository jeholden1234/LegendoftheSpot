using UnityEngine;
using System.Collections.Generic;



// Represents one response the player can choose
[System.Serializable]
public class DialogueChoice {
    public string choiceText; // Text displayed on the button
    public int nextNodeIndex; // Which dialogue node to show next
}



// Represents one section of NPC dialogue
[System.Serializable]
public class DialogueNode {
    
    [TextArea(2, 4)]        //makes the dialogue field larger in the Inspector
    public string dialogueText;


    //list to store all choices available at this dialogue node
    public List<DialogueChoice> choices = new List<DialogueChoice>();
}


// ScriptableObject means this stores data as a reusable Unity asset
[CreateAssetMenu(fileName = "NewNPCData",
    menuName = "Legend of the Spot/NPC Data")]
public class NPCData : ScriptableObject {

    public string npcName;      // Name displayed in the dialogue UI

    public List<DialogueNode> dialogueNodes = new List<DialogueNode>(); // dialogue nodes belonging to this NPC
}


