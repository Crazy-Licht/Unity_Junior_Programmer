using UnityEngine;

public class OutOfDog : MonoBehaviour
{
    [SerializeField] private float leftBound; // Référence
    [SerializeField] private float bottomBound; // Référence
    [SerializeField] private bool isBottom; // Référence
    [SerializeField] private bool isLeft; // Référence

    // Update is called once per frame
    void Update()
    {
        // Détruit le chien si la position X est audelà de la limite
        if (isLeft && transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }

        // détruit la balle si hors limite
        else if(isBottom && transform.position.y < bottomBound)
        {
            Debug.Log("Game Over");
            Destroy(gameObject);
        }
    }
}
