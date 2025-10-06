using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClientItem : MonoBehaviour
{
    int itemNumber;
    string itemName;
    string food1 = "Lapsha";
    string food2 = "Sushi";
    string food3 = "Burger";
    string food4 = "Pizza";

    private bool isChecked = false;
    private bool isInputEnabled = false; 

    public AudioClip audioLapsha;
    public AudioClip audioSushi;
    public AudioClip audioBurger;
    public AudioClip audioPizza;

    public AudioClip audioCorrect; 
    public AudioClip audioIncorrect;

    private AudioSource audioSource;

    public GameObject itemImageUI1;
    public GameObject itemImageUI2;
    public GameObject itemImageUI3;
    public GameObject itemImageUI4;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        itemNumber = Random.Range(1, 5);

        if (itemImageUI1 != null) itemImageUI1.SetActive(false);
        if (itemImageUI2 != null) itemImageUI2.SetActive(false);
        if (itemImageUI3 != null) itemImageUI3.SetActive(false);
        if (itemImageUI4 != null) itemImageUI4.SetActive(false);

        if (itemNumber == 1)
        {
            itemName = food1;
        }
        else if (itemNumber == 2)
        {
            itemName = food2;
        }
        else if (itemNumber == 3)
        {
            itemName = food3;
        }
        else if (itemNumber == 4)
        {
            itemName = food4;
        }
        isInputEnabled = false; 
    }

    public void DisplayCustomerRequest()
    {
        Debug.Log("Покупатель просит: " + itemName); 

        AudioClip clipToPlay = null;

        if (itemNumber == 1)
            clipToPlay = audioLapsha;
        else if (itemNumber == 2)
            clipToPlay = audioSushi;
        else if (itemNumber == 3)
            clipToPlay = audioBurger;
        else if (itemNumber == 4)
            clipToPlay = audioPizza;

        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }

        if (itemImageUI1 != null) 
        {
            itemImageUI1.SetActive(true); 
        }
        if (itemImageUI2 != null) 
        {
            itemImageUI2.SetActive(true); 
        }
        if (itemImageUI3 != null) 
        {
            itemImageUI3.SetActive(true); 
        }
        if (itemImageUI4 != null) 
        {
            itemImageUI4.SetActive(true); 
        }


        isInputEnabled = true; 
    }
    void Update()
    {
        
        if (isInputEnabled && isChecked == false) 
        {
            CheckPlayerInput();
        }
    }

    void CheckPlayerInput()
    {
        AudioClip CustomerfeedbackClip = null;
        bool isCorrect = false;
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            isCorrect = (itemNumber == 1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            isCorrect = (itemNumber == 2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            isCorrect = (itemNumber == 3);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            isCorrect = (itemNumber == 4);
        }
        else
        {
            return;
        }

        if (itemImageUI1 != null) 
        {
            itemImageUI1.SetActive(false);
        }
        if (itemImageUI2 != null)
        {
            itemImageUI2.SetActive(false);
        }
        if (itemImageUI3 != null) 
        {
            itemImageUI3.SetActive(false);
        }
        if (itemImageUI4 != null) 
        {
            itemImageUI4.SetActive(false);
        }


        if (isCorrect)
        {
            CustomerfeedbackClip = audioCorrect;
        }
        else
        {
            CustomerfeedbackClip = audioIncorrect;
        }


        if (CustomerfeedbackClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(CustomerfeedbackClip);
        }

        isChecked = true;
        isInputEnabled = false; 
    }
     
}
