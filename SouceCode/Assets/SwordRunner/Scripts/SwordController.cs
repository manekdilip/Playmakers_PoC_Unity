using DG.Tweening;
using Hanzzz.MeshSlicerFree;
using System;
using UnityEngine;

public class SwordController : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 restingLocalPosition = new Vector3(0.5f, -0.5f, 1.0f);
    public float positionFollowSpeed = 12f;
    public float idleBobAmount = 0.01f;
    public float idleBobSpeed = 1f;

    [Header("Drag Interaction")]
    public int dragMouseButton = 1;
    public float dragRotationSpeed = 3f;

    [Space]
    public GameObject tntBlastEffect;

    public static event Action TNTBlasted;

    private Quaternion initialLocalRotation;
    private Quaternion currentDragRotation;
    private float initialZAngle;
    private float timer;

    bool canMove = true;

    //Player events
    private void OnEnable()
    {
        PlayerController.LevelCompleted += StopMovement;
        PlayerController.LevelFailed += StopMovement;
    }

    private void OnDisable()
    {
        PlayerController.LevelCompleted -= StopMovement;
        PlayerController.LevelFailed -= StopMovement;
    }

    void Start()
    {
        initialLocalRotation = transform.localRotation;
        currentDragRotation = initialLocalRotation;
        initialZAngle = initialLocalRotation.eulerAngles.z;
    }

    //Stop movement
    void StopMovement()
    {
        canMove = false;
    }

    void Update()
    {
        if (!canMove) return;

        // 1. Positional Logic (Always Active) - Same as before
        timer += Time.deltaTime * idleBobSpeed;
        float bobX = Mathf.Sin(timer) * idleBobAmount;
        float bobY = Mathf.Cos(timer * 0.5f) * idleBobAmount;
        Vector3 targetPosition = restingLocalPosition + new Vector3(bobX, bobY, 0);

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * positionFollowSpeed);

        // 2. Rotation Logic (Drag-Dependent)
        if (Input.GetMouseButton(0))
        {
            float inputX = Input.GetAxis("Mouse X");
            float inputY = Input.GetAxis("Mouse Y");

            float rotationChangeY = inputX * dragRotationSpeed;
            float rotationChangeX = -inputY * dragRotationSpeed;

            // Accumulate rotation for the SwordHolder
            Quaternion rotationX = Quaternion.Euler(rotationChangeX, 0f, 0f);
            Quaternion rotationY = Quaternion.Euler(0f, rotationChangeY, 0f);

            currentDragRotation *= rotationY;
            currentDragRotation *= rotationX;

            // Apply Clamping
            Vector3 currentEuler = currentDragRotation.eulerAngles;
            currentEuler.x = NormalizeAngle(currentEuler.x);
            currentEuler.y = NormalizeAngle(currentEuler.y);

            currentEuler.x = Mathf.Clamp(currentEuler.x, -75f, 75f);
            currentEuler.y = Mathf.Clamp(currentEuler.y, -90f, 90f);
            currentEuler.z = initialZAngle;

            currentDragRotation = Quaternion.Euler(currentEuler);
            transform.localRotation = currentDragRotation;
        }
    }

    private float NormalizeAngle(float angle)
    {
        if (angle > 180)
            angle -= 360;
        return angle;
    }

    //Trigger events based on collisions
    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            //Enemy triggers
            case "Enemy":
                other.GetComponent<Rigidbody>().isKinematic = true;
                other.GetComponent<Collider>().enabled = false;
                MeshSlicerTest slicer = other.GetComponent<MeshSlicerTest>();

                //Do slice of enemy
                if (slicer != null)
                {
                    slicer.SliceSkinned();
                }
                break;

            //Bullet triggers
            case "Bullet":
                other.GetComponent<Collider>().enabled = false;
                other.transform.DOScale(0, 0.1f).OnComplete(()=> other.gameObject.SetActive(false));
                break;

            //TNT triggers
            case "TNT":
                TNTBlasted?.Invoke();
                tntBlastEffect.SetActive(true);
                other.transform.DOScale(0, 0.2f).OnComplete(() => other.gameObject.SetActive(false));
                break;
        }
    }
}
