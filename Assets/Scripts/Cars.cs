using UnityEngine;
using UnityEngine.InputSystem;

public class Cars : MonoBehaviour
{
    #region Variables
    [SerializeField] private float speed; // Référence de la vitesse
    [SerializeField] private float turnSpeed; // Référence de la vitesse de changement de direction

    Vector2 moveInput; // Référence du vecteur en 2 dimenssion

    public InputAction moveAction; // Référence de l'input système
    #endregion

    #region Functions
    void OnEnable()
    {
        moveAction.Enable();
    }

    void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        // Mouvement du véhicule vers l'avant ou l'arrière
        transform.Translate(moveInput.y * speed * Time.deltaTime * Vector3.forward);

        // Movement du véhicule vers la droite ou la gauche
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * moveInput.x);
    }

    void OnDisable()
    {
        moveAction.Disable();
    }
    #endregion
}