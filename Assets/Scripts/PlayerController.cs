using JetBrains.Annotations;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    public Vector3 mousePos;

    RaycastHit2D raycastHit2D;
    public Transform preHoverObject, nextHoverObject;

    public bool mouseDown;

    public TMP_Text descriptionText;
    public TMP_Text loreText;
    public hoverText hoverText;
    public GameObject hoverBackground;

    public Object textBubble;
    public Object playerTextBubble;

    bool textSpawned;

    public Wallet wallet;

    public AK.Wwise.Event tokenPaid;
    public AK.Wwise.Event tokenDeclined;
    public AK.Wwise.Event messagePopup;

    public AK.Wwise.Event sellFurniture;
    public AK.Wwise.Event sellTeddy;
    public AK.Wwise.Event sellPoster;
    public AK.Wwise.Event sellPhoto;
    public AK.Wwise.Event sellSports;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        GameObject[] gameObjectArray = GameObject.FindGameObjectsWithTag("Sellable");
        

        //start of the game script 
        for (int i = 0; i < 4; i++)
        {
            Message();
        }
    }

    // Update is called once per frame
    void Update()
    {
        pointAndClick();

        if (Input.GetMouseButtonDown(0))
        {
            mouseDown = true;
        }
        else
        {
            mouseDown = false;
        }

        //payToken();
        testPlayer();
    }

    void pointAndClick()
    {
        //Getting the Co-ords of the mousePosition in game
        mousePos = Input.mousePosition;
        Ray mouseRay = Camera.main.ScreenPointToRay(mousePos);

        preHoverObject = nextHoverObject;

        //Get a raycast and save the object in 'nextHoverObject'
        raycastHit2D = Physics2D.Raycast(mouseRay.origin, mouseRay.direction);
        nextHoverObject = raycastHit2D ? raycastHit2D.collider.transform : null;

        //if we did hit something
        if (nextHoverObject)
        {
            //Set Cursor mode to hovering

            if (nextHoverObject.gameObject.tag == "Sellable")
            {
                nextHoverObject.GetComponent<SpriteRenderer>().color = Color.red;

                ShowText();

                if (Input.GetMouseButtonDown(0))
                {
                    SellItem();
                }
            }


            //Check if the object hovered before and after are equal to each other, if not, change to normal cursor
            if (preHoverObject && nextHoverObject && preHoverObject.GetEntityId() != nextHoverObject.GetEntityId() && preHoverObject.gameObject.tag != "ui")
            {
                preHoverObject.GetComponent<SpriteRenderer>().color = Color.white;
                HideText();
            }
        }

        else
        {
            HideText();

            if (preHoverObject && preHoverObject.gameObject.tag != "ui")
            {
                preHoverObject.GetComponent<SpriteRenderer>().color = Color.white;

            }

        }
    }

    public void SellItem()
    {
        Destroy(nextHoverObject.gameObject);

        if (nextHoverObject.gameObject.name == "Furniture")
        {
            sellFurniture.Post(gameObject);
        }
        else if (nextHoverObject.gameObject.name == "Teddy")
        {
            sellTeddy.Post(gameObject);
        }
        else if (nextHoverObject.gameObject.name == "Poster")
        {
            sellPoster.Post(gameObject);
        }
        else if (nextHoverObject.gameObject.name == "Sports")
        {
            sellSports.Post(gameObject);
        }
        else if (nextHoverObject.gameObject.name == "Photo")
        {
            sellPhoto.Post(gameObject);
        }

        wallet.walletTotal += hoverText.number;
    }


    public void testPlayer()
    {
        if (nextHoverObject.parent.name == "playerTest" && Input.GetMouseButtonDown(0) && wallet.walletTotal != 0)
        {
            Message();
            wallet.walletTotal -= 1;
            tokenPaid.Post(gameObject);
        }
        else if (nextHoverObject.parent.name == "playerTest" && Input.GetMouseButtonDown(0) && wallet.walletTotal == 0)
        {
            spawnAiText("Access restricted.Please give up something of value to continue chatting.");
            tokenDeclined.Post(gameObject);
        }
    }

    /*
    public void testPlayer()
    {
        if (nextHoverObject.parent.name == "playerTest" && Input.GetMouseButtonDown(0) && wallet.walletTotal != 0)
        {
            spawnPlayerText("Player");
            wallet.walletTotal -= 1;
            tokenPaid.Post(gameObject);
        }
        else if (nextHoverObject.parent.name == "playerTest" && Input.GetMouseButtonDown(0) && wallet.walletTotal == 0)
        {
            tokenDeclined.Post(gameObject);
        }
    }
    */

    public void payToken()
    {
        if (nextHoverObject.parent.name == "PayToken" && Input.GetMouseButtonDown(0) && wallet.walletTotal != 0)
        {
            wallet.walletTotal -= 1;

            spawnAiText("AI");
            tokenPaid.Post(gameObject);

        }
        else if (nextHoverObject.parent.name == "PayToken" && Input.GetMouseButtonDown(0) && wallet.walletTotal == 0)
        {
            tokenDeclined.Post(gameObject);
        }
    }

    public void ShowText()
    {
        descriptionText.gameObject.SetActive(true);
        descriptionText.text = "This sells for " + hoverText.number + " tokens";
        descriptionText.transform.position = mousePos - new Vector3(-120, 80, 0);


        loreText.gameObject.SetActive(true);
        loreText.text = "blah blah blah";
        loreText.transform.position = mousePos - new Vector3(-120, 240, 0);
    }

    public void HideText()
    {
        descriptionText.gameObject.SetActive(false);
        loreText.gameObject.SetActive(false);
        hoverBackground.gameObject.SetActive(false);
    }

    public void spawnAiText(string text)
    {
        if (!textSpawned)
        {
            Instantiate(textBubble, new Vector3(-0.931f, -6, -6.2f), Quaternion.identity);
            textSpawned = true;
        }
        else
        {
            GameObject[] gameObjectArray2 = GameObject.FindGameObjectsWithTag("textBubbles");
            int numberOfBubbles = gameObjectArray2.Length;
            Debug.Log(numberOfBubbles);

            for (int i = 0; i < numberOfBubbles; i++)
            {
                gameObjectArray2[i].transform.position += new Vector3(0, 1, 0);
            }

            if (numberOfBubbles >= 4)
            {

                DestroyImmediate(gameObjectArray2[0], true);
                Debug.Log("destroyed");
            }



            Object textBubblePopup = Instantiate(textBubble, new Vector3(-0.931f, (-6), -6.2f), Quaternion.identity);
            textBubblePopup.GetComponent<textBubble>().message = text;
            messagePopup.Post(gameObject);

        }
    }
    public void spawnPlayerText(string text)
    {
        if (!textSpawned)
        {
            Instantiate(playerTextBubble, new Vector3(2.9f, -6, -6.2f), Quaternion.identity);
            textSpawned = true;
        }
        else
        {
            GameObject[] gameObjectArray2 = GameObject.FindGameObjectsWithTag("textBubbles");
            int numberOfBubbles = gameObjectArray2.Length;
            Debug.Log(numberOfBubbles);

            for (int i = 0; i < numberOfBubbles; i++)
            {
                gameObjectArray2[i].transform.position += new Vector3(0, 1, 0);
            }

            if (numberOfBubbles >= 4)
            {

                DestroyImmediate(gameObjectArray2[0], true);
                Debug.Log("destroyed");
            }

            Object textBubblePopup = Instantiate(playerTextBubble, new Vector3(2.9f, (-6), -6.2f), Quaternion.identity);
            textBubblePopup.GetComponent<textBubble>().message = text;
            messagePopup.Post(gameObject);

        }
    }
    void Message()
    {
        string line = ReadTxtFile.Instance.NextLine();
        if (line != null)
        {
            string[] split = ReadTxtFile.Instance.SplitLineCodes(line);

            switch (split[0])
            {
                case "Ai":
                    AiFace(split[1]);
                    spawnAiText(split[2]);
                    break;
                case "Player":
                    spawnPlayerText(split[1]);
                    break;
                case "PlayerChoice":
                    //to implement
                    Debug.Log("Error: player choices not implenented yet");
                    spawnPlayerText("Error: Choices Unavailable; " + split[1]);
                    break;
                default:
                    Debug.Log("Error: incorrect user code; " + split[0]);
                    spawnPlayerText("Error: Wrong User Code");
                    break;
            }
        }
        else
        {
            spawnPlayerText("Error: Ran Out of Script");
        }
    }

    public SpriteRenderer AIFaceSprite;
    public Sprite Kawai_Happy;
    public Sprite Thinking_Judgmental;
    public Sprite Trollface;
    public Sprite Holds_Laughter;
    public Sprite Npc_Holdout;
    public Sprite Finger_Up;
    public Sprite NPC;

    void AiFace(string Aicode)
    {
        switch (Aicode)
        {
            case "Kawai_Happy":
                AIFaceSprite.sprite = Kawai_Happy;
                break;
            case "Thinking_Judgmental":
                AIFaceSprite.sprite = Thinking_Judgmental;
                break;
            case "Trollface":
                AIFaceSprite.sprite = Trollface;
                break;
            case "Holds_Laughter":
                AIFaceSprite.sprite = Holds_Laughter;
                break;
            case "Npc_Holdout":
                AIFaceSprite.sprite = Npc_Holdout;
                break;
            case "Finger_Up":
                AIFaceSprite.sprite = Finger_Up;
                break;
            case "NPC":
                AIFaceSprite.sprite = NPC;
                break;
            default:
                Debug.Log("Error: incorrect user code; " + Aicode);
                break;
        }
    }
}

