using JetBrains.Annotations;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float ForceLevel;
    public float NumberTio;
    public TextMeshProUGUI LevelOfStrenght;
    public TextMeshProUGUI NumberOfTio;
    public AudioSource CrunchNoise;
    public AudioSource ForceUp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NumberTio = 0F;
        ForceLevel = 0F;
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public void GiveLifeToTio()
    {
      
        NumberTio += 1F;
        NumberOfTio.text = NumberTio.ToString("00");
       

    }
        
    public void EatTio()
    {
        if(NumberTio > 0)
        {

            NumberTio -= 1F;
            NumberOfTio.text = NumberTio.ToString("00");
            if (ForceLevel < 5F)
            {
                ForceLevel += 0.1F;
                LevelOfStrenght.text = ForceLevel.ToString("00.00");
                ForceUp.Play();

               
            }

            
          
        }
        

        


    }

   
 
}
