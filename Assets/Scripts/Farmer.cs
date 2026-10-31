using UnityEngine;
using UnityEngine.InputSystem;

public class Farmer : MonoBehaviour
{
    [SerializeField] private float speed; // Référence de la vitesse du fermier
    [SerializeField] private float xRange; // Référence de la range maximum de déplacement du fermier

    [SerializeField] private GameObject projectilePrefab; // Référence de l'objet préfabriquer servant de projectile

    [SerializeField] private Vector2 horizontalInput; // Référence de l'input horizontale du fermier

    public InputAction moveAction; // Référence de l'input de mouvement
    public InputAction fireAction; // Référence de l'input de tire

    void OnEnable()
    {
        moveAction.Enable();
        fireAction.Enable();
    }

    void Update()
    {
        if(transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }

        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        horizontalInput = moveAction.ReadValue<Vector2>();

        transform.Translate(speed * Time.deltaTime * horizontalInput * Vector3.right);

        if (fireAction.triggered)
        {
            // Instance des projectiles par le fermier
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }

    void OnDisable()
    {
        moveAction.Disable();
        fireAction.Disable();
    }
}