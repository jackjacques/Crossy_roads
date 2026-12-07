using System.Collections;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Paramètres de déplacement")]
    public float jumpDuration = 0.15f;
    public float jumpHeight = 0.5f;
    public int maxHorizontalBound = 6; // Limite gauche/droite (-6 à +6)
    public LayerMask obstacleLayer;    // Layer des arbres/rochers bloquants

    private bool isMoving = false;

    void Update()
    {
        if (isMoving) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        Vector3 direction = Vector3.zero;

        // Inputs (Flèches ou ZQSD / WASD)
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            direction = Vector3.forward;
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            direction = Vector3.back;
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            direction = Vector3.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            direction = Vector3.right;

        if (direction != Vector3.zero)
        {
            TryMove(direction);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Vehicle"))
        {
            // Aplatit légèrement le poulet pour l'effet visuel
            transform.localScale = new Vector3(1.2f, 0.2f, 1.2f);
            GameManager.Instance?.TriggerGameOver();
        }
    }

    void TryMove(Vector3 direction)
    {
        // Orienter le joueur vers la direction choisie
        transform.rotation = Quaternion.LookRotation(direction);

        Vector3 targetPos = transform.position + direction;
        // Arrondir pour éviter toute dérive flottante sur la grille
        targetPos.x = Mathf.Round(targetPos.x);
        targetPos.z = Mathf.Round(targetPos.z);

        // 1. Vérifier les limites gauche/droite de la map
        if (Mathf.Abs(targetPos.x) > maxHorizontalBound)
            return;

        // 2. Vérifier s'il y a un obstacle fixe (arbre, rocher) sur la case cible
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, direction, 1f, obstacleLayer))
            return;

        StartCoroutine(JumpRoutine(targetPos));
        GameManager.Instance?.PlayJumpSound();
    }

    IEnumerator JumpRoutine(Vector3 targetPos)
    {
        isMoving = true;
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / jumpDuration;

            // Déplacement horizontal linéaire + parabole verticale pour le saut
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);
            currentPos.y = Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position = currentPos;
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
    }
}
