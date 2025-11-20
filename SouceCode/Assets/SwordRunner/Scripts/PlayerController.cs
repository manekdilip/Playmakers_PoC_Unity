using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();
    //Forward movement settings
    public float forwardSpeed = 5f;
    public float slideSpeed = 7f;
    public float reachThreshold = 0.1f;

    [Space]
    //Rotation settings
    public float rotationSmoothTime = 0.15f;
    public float maxUpAngle = 20f;
    public float maxDownAngle = -20f;

    private int index = 0;
    private bool canMove = false;

    private Transform currentWaypoint => (index < waypoints.Count) ? waypoints[index] : null;

    public static event Action LevelCompleted;
    public static event Action LevelFailed;

    //Events
    private void OnEnable()
    {
        SwordController.TNTBlasted += ShowGameOverEffect;
        GameManager.OnGameStarted += StartMovement;
    }

    private void OnDisable()
    {
        SwordController.TNTBlasted -= ShowGameOverEffect;
        GameManager.OnGameStarted -= StartMovement;
    }

    void StartMovement()
    {
        canMove = true;
    }

    void Update()
    {
        if(!canMove) return;

        //Forward movement
        transform.Translate(forwardSpeed * Time.deltaTime * Vector3.forward);

        if(currentWaypoint == null) return;
        MoveTowardsEnemy();
        RotateTowardsEnemy();

        //Next waypoint
        if (HasReachedEnemy())
        {
            index++;
        }
    }

    //Smoothly move player towards enemy's position
    void MoveTowardsEnemy()
    {
        // Smooth slide towards enemy
        Vector3 targetPos = new Vector3(currentWaypoint.position.x, currentWaypoint.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * slideSpeed);
    }

    //Rotate player to face enemy based on vertical difference
    void RotateTowardsEnemy()
    {
        float yDiff = currentWaypoint.position.y - transform.position.y;

        // Map normalized value to angle range
        float normalized = Mathf.Clamp(yDiff, -1f, 1f);
        float targetAngleX = Mathf.Lerp(maxDownAngle, maxUpAngle, (normalized + 1f) * 0.5f);
        transform.DORotate(new Vector3(targetAngleX, 0f, 0f), 1f);
    }

    bool HasReachedEnemy()
    {
        float distance = Mathf.Abs(transform.position.z - currentWaypoint.position.z);
        return distance <= reachThreshold;
    }

    //Trigger events based on collisions
    private void OnTriggerEnter(Collider other)
    {
        switch(other.tag)
        {
            //Enemy triggers
            case "Enemy":
                ShowGameOverEffect();
                break;

            //Bullet triggers
            case "Bullet":
                ShowGameOverEffect();
                other.transform.DOScale(0, 0.2f).OnComplete(() => other.gameObject.SetActive(false));
                break;

            //Finish line triggers
            case "Finish":
                canMove = false;
                LevelCompleted?.Invoke();
                break;
        }
    }

    //Show game over effect by tilting the player
    public void ShowGameOverEffect()
    {
        canMove = false;
        LevelFailed?.Invoke();

        transform.DOKill();
        transform.DORotate(new Vector3(0f, 0f, -30f), 0.5f);
    }
}
