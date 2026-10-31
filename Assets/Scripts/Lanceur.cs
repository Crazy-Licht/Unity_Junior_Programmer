using UnityEngine;
using UnityEngine.InputSystem;

public class Lanceur : MonoBehaviour
{
    [SerializeField] private GameObject dogPrefab; //
    
    public InputAction fireAction; //

    // Start is called before the first frame update
    void OnEnable()
    {
        fireAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (fireAction.triggered)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }

    void OnDisable()
    {
        fireAction.Disable();
    }
}