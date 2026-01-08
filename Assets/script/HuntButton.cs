using System.Runtime.CompilerServices;
using UnityEditor.Build.Content;
using UnityEngine;

public class HuntButtoon : MonoBehaviour
{


    public GameManager GameManager;
    public float NumberOfPrey;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    
    }

    public void GoHunt()
    {
        GameManager.NumberTio -= 1F;
        
    }
    


    //game object.setactive


}
