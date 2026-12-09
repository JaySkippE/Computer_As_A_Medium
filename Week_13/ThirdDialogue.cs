using TMPro;
using UnityEngine;
using System.Collections;

public class ThirdDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;

    public string[] dialogues =
    {
        "You have found my secret area!",
        "Congratulation! You succeed through the finals!",
        "Professor Pan is best professor! Don't you agree?"
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ShowDialogue());
        }
    }
    IEnumerator ShowDialogue()
    {
        for (int i = 0; i < dialogues.Length; i++)
        {
            dialogueText.text = dialogues[i];
            //dialogueText.text = dialogues[0];
            //dialogueText.text = "You have found my secret area!";

            //second time
            //dialogueText.text = dialogues[1];
            //dialogueText.text = "Congratulation! You succeed through the finals!";

            //third time
            //dialogueText.text = dialogues[2];
            //dialogueText.text = "Professor Pan is best professor! Don't you agree?";

            yield return new WaitForSeconds(3f);
        }

        dialogueText.text = "";
    }
}
