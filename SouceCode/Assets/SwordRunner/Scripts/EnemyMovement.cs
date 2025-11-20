using DG.Tweening;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveRadius = 3f;     // Max sideways movement
    public float minTime = 0.6f;      // Minimum tween time
    public float maxTime = 1.2f;      // Maximum tween time
    public Ease moveEase = Ease.InOutSine;

    private float startX;
    private Tween moveTween;

    void Start()
    {
        startX = transform.position.x;
        MoveRandomly();
    }

    //Continually move enemy left and right randomly
    void MoveRandomly()
    {
        float randomX = startX + Random.Range(-moveRadius, moveRadius);
        float randomTime = Random.Range(minTime, maxTime);

        // Kill previous tween if exists
        moveTween?.Kill();

        moveTween = transform.DOMoveX(randomX, randomTime).SetEase(moveEase)
            .OnComplete(() =>
            {
                // After each move, start a new random move
                MoveRandomly();
            });
    }
}
