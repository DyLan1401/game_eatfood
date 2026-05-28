using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetController : MonoBehaviour
{
    private Animator myAnimator;
    //tên pet
    public string petName = "Trâu";

    //thanh ?ói b?ng
    public float hunger = 100f;
    //thanh h?nh phúc
    public float happiness = 100f;

    //t?c ?? gi?m ch? s? ?ói và h?nh phúc
    public float hungerDecayRate = 2f;
    public float happinessDecayRate = 1.5f;

    // ??nh ngh?a các tr?ng thái b?ng Enum
    public enum PetMood { Happy, Hungry, Sad }
    public PetMood currentMood = PetMood.Happy;

    // Start is called before the first frame update
    void Start()
    {
        myAnimator = GetComponent<Animator>();
        Debug.Log("Xin chào, mình là " + petName + ".Mình ?ã s?n sàng.!!");
    }

    // Update is called once per frame
    void Update()
    {
        //
        hunger -= hungerDecayRate * Time.deltaTime;
        happiness -= happinessDecayRate * Time.deltaTime;

        //
        hunger = Mathf.Clamp(hunger, 0f, 100f);
        happiness = Mathf.Clamp(happiness, 0f, 100f);

        UpdateMood();
    }

    void UpdateMood()
    {
        if(hunger < 30f)
        {
            currentMood = PetMood.Hungry;
            myAnimator.SetInteger("moodState", 1); // Chuy?n Animation sang ?ói
        }
        else if(happiness < 40f)
        {
            currentMood = PetMood.Sad;
            myAnimator.SetInteger("moodState", 2); // Chuy?n Animation sang Bu?n

        }
        else
        {
            currentMood = PetMood.Happy;
            myAnimator.SetInteger("moodState", 0); // Chuy?n Animation sang H?nh phúc

        }
    }
}
