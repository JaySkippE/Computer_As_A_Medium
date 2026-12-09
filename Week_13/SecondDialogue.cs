using TMPro;
using UnityEngine;
using System.Collections;

public class SecondDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;

    public string[] dialogues =
    {
        "Score at least 50 points to win!",
        "Be aware of your surrounding!",
        "Good Luck!"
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
            //dialogueText.text = "Score at least 50 points to win!";

            //second time
            //dialogueText.text = dialogues[1];
            //dialogueText.text = "Be aware of your surrounding!";

            //third time
            //dialogueText.text = dialogues[2];
            //dialogueText.text = "Good Luck!";

            yield return new WaitForSeconds(3f);
        }

        dialogueText.text = "";
    }
}
