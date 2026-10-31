using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlaneController : MonoBehaviour
{
    [SerializeField] private float speed; //
    [SerializeField] private GameObject needle; //

    float movement; // Référence à l'input de mouvement
    float vehiculeSpeed; //
    float rotate; // Référence l'input d'inclinaison
    float startPosition = 220f, endPosition = -45f; //
    float desirePosition; //

    public InputAction moveAction; // Référence de l'input de mouvement

    void OnEnable()
    {
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 inputMove = moveAction.ReadValue<Vector2>();

        // mouvement avant/arrière de l'avion
        movement = inputMove.y * speed * Time.deltaTime;
        transform.Translate(Vector3.back * movement);

        // changement de direction
        rotate = inputMove.x * speed * Time.deltaTime;
        transform.Rotate(Vector3.right * rotate);

        //vehiculeSpeed;
        UpdateNeedle();
    }

    void UpdateNeedle()
    {
        desirePosition = startPosition - endPosition;
        float temp = vehiculeSpeed / 180;
        needle.transform.eulerAngles = new Vector3(0, 0, (startPosition - temp * desirePosition));
    }

    void OnDisable()
    {
        moveAction.Disable();
    }
}