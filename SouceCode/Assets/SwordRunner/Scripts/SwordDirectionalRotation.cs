using UnityEngine;

public class SwordDirectionalRotation : MonoBehaviour
{
    public float smallMovementThreshold = 0.01f;
    public float dominanceThreshold = 0.02f;

    private enum SwipeDir { None, Left, Right, UpDown }
    private SwipeDir lastDirection = SwipeDir.None;
    private bool isDragging = false, canRotate = true;

    private void OnEnable()
    {
        PlayerController.LevelCompleted += StopRotation;
        PlayerController.LevelFailed += StopRotation;
    }

    private void OnDisable()
    {
        PlayerController.LevelCompleted -= StopRotation;
        PlayerController.LevelFailed -= StopRotation;
    }

    void StopRotation()
    {
        canRotate = false;
    }

    //Check for drag and apply rotation
    void Update()
    {
        if (!canRotate) return;

        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastDirection = SwipeDir.None;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            lastDirection = SwipeDir.None;

            // Reset rotation to neutral
            transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }

        if (!isDragging) return;

        float mx = Input.GetAxis("Mouse X");
        float my = Input.GetAxis("Mouse Y");

        // Ignore extremely small movements
        if (Mathf.Abs(mx) < smallMovementThreshold && Mathf.Abs(my) < smallMovementThreshold)
            return;

        SwipeDir current = DetermineDirection(mx, my);

        // Apply rotation only if direction changed
        if (current != lastDirection)
        {
            ApplyInstantRotation(current);
            lastDirection = current;
        }
    }

    //Determine drag direction
    private SwipeDir DetermineDirection(float mx, float my)
    {
        float ax = Mathf.Abs(mx);
        float ay = Mathf.Abs(my);

        // HORIZONTAL
        if (ax > ay + dominanceThreshold)
        {
            return mx > 0f ? SwipeDir.Right : SwipeDir.Left;
        }

        // VERTICAL
        if (ay > ax + dominanceThreshold)
        {
            return SwipeDir.UpDown;
        }

        return lastDirection;
    }

    //Apply instant rotation
    private void ApplyInstantRotation(SwipeDir dir)
    {
        float z = 0f;

        switch (dir)
        {
            case SwipeDir.Right:
                z = 180f;
                break;
            case SwipeDir.Left:
                z = 0f;
                break;
            case SwipeDir.UpDown:
                z = 90f;
                break;
        }

        transform.localRotation = Quaternion.Euler(0f, 0f, z);
    }
}
