using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{

    private Animator anim;
    private InputSystem_Actions controls;
    public GameObject power;
    void Start()
    {

    }

    void Awake()
    {
        anim = GetComponent<Animator>();
        controls = new InputSystem_Actions();
        controls.Player.Attack.ApplyBindingOverride("<Keyboard>/leftCtrl");
    }

    void Update()
    {
        
        if (controls.Player.Attack.WasPressedThisFrame())
        {
            Animar();
        }

    }

    void Animar ()
    {
        
        StartCoroutine(RestartAnimation());

    }

    public IEnumerator RestartAnimation()
    {
        anim.SetBool("isSendingMagic", true);
        yield return new WaitForSecondsRealtime(1.0f);
        power.transform.position = transform.position; 
        power.SendMessage("Shoot");
        anim.SetBool("isSendingMagic", false);
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }
}

