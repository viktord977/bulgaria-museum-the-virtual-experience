using UnityEngine;

public class Music1 : MonoBehaviour
{
    [SerializeField] private AudioSource music1;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        music1.PlayDelayed(10f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
