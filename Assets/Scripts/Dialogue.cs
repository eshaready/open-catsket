using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.ComponentModel;

[System.Serializable]
public struct DialogueLine
{
    public string text;
    public Character character;
    public string expression;
    public bool isLeft; // True for left, false for right
   
}

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public Image characterImageLeft;
    public Image characterImageRight;
    public Image bgImg;
    public GameObject prompt;
    public DialogueLine[] lines;
    public float textSpeed;

    private int index;
    private bool dialogueBegun;
   

    // Start is called before the first frame update
    void Start()
    {
        textComponent.text = string.Empty;
        characterImageLeft.enabled = false;
        characterImageRight.enabled = false;
        dialogueBegun = false;
        gameObject.SetActive(false);
        bgImg.enabled = false;
        

        //StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.T))
        {
            if (textComponent.text == lines[index].text)
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index].text;
            }
        }
    }

    public void StartDialogue()
    {
        if (!dialogueBegun)
        {
            textComponent.text = string.Empty;
            dialogueBegun = true;
            gameObject.SetActive(true);
            bgImg.enabled=true;
            FollowPlayer.dontMove = true;
            prompt.SetActive(false);
            index = 0;
            DisplayCharacterImage();
            StartCoroutine(TypeLine());
        }
        
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].text.ToCharArray())
        {
            textComponent.text += c;

            if (lines[index].isLeft)
            {
                EventBus.Publish<TextEventYou>(new TextEventYou());
            }
            else
            {
                EventBus.Publish<TextEventThem>(new TextEventThem());
            }
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            DisplayCharacterImage();
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
            dialogueBegun = false;
            bgImg.enabled = false;
            FollowPlayer.dontMove = false;
            characterImageLeft.enabled = false;
            characterImageRight.enabled = false;
        }
    }

    void DisplayCharacterImage()
    {
        if (lines[index].character != null)
        {
            Sprite expressionSprite = GetExpressionSprite(lines[index].character, lines[index].expression);
            if (expressionSprite != null)
            {
                if (lines[index].isLeft)
                {
                    characterImageLeft.sprite = expressionSprite;
                    characterImageLeft.enabled = true;
                    characterImageRight.enabled = false; // Hide the right image if the character is on the left
                }
                else
                {
                    characterImageRight.sprite = expressionSprite;
                    characterImageRight.enabled = true;
                    characterImageLeft.enabled = false; // Hide the left image if the character is on the right
                }
            }
        }
    }

    Sprite GetExpressionSprite(Character character, string expression)
    {
        switch (expression.ToLower())
        {
            case "happy":
                return character.happy;
            case "neutral":
                return character.neutral;
            case "sad":
                return character.sad;
            case "confused":
                return character.confused;
            case "extra":
                return character.extra;
            case "excited":
                return character.excited;
            default:
                return null;
        }
    }
}
