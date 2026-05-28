using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // C?n th? vi?n này ?? ?i?u khi?n Slider
public class UIManager : MonoBehaviour
{

    public PetController pet; // Kéo th? ??i t??ng Pet vào ?ây qua Inspector
    public Slider hungerSlider;
    public Slider happinessSlider;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hungerSlider.value = pet.hunger;
        happinessSlider.value = pet.happiness;
    }

    public void OnFeedButtonClick()
    {
        pet.hunger += 25f; // T?ng ch? s? ?ói lên
        Debug.Log("?ã cho Pet ?n! Ngoàm ngoàm!");
    }
    public void OnHappyButtonClick()
    {
        pet.happiness += 10f;
        Debug.Log("T?ng thi?n c?m v?i pet!");
    }
}
