using UnityEngine;

public class ColectObjects : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectable10s"))
        {
            other.gameObject.SetActive(false);
        } 
        else if (other.gameObject.CompareTag("CollectableColor"))
        {
            other.gameObject.SetActive(false);
        } 
        else if (other.gameObject.CompareTag("Collectable"))
        {
            other.gameObject.SetActive(false);
        }
    }

}
