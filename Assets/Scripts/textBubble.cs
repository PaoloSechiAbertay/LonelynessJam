using TMPro;
using UnityEngine;

public class textBubble : MonoBehaviour
{

    public TMP_Text textBubbleWords;
    public string message = "Unset Text";
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textBubbleWords.text = message;
    }

    // Update is called once per frame
    void Update()
    {
        //textBubbleWords.text = "I'm an A.I!";
    }



}
