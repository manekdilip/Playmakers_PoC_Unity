using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public Transform player;
    public Transform bullet;

    [Space]
    public float distance = 100f;
    public float bulletSpeed = 20f;

    private bool isFired = false, isChecked = false;

    //Player events
    private void OnEnable()
    {
        PlayerController.LevelFailed += StopBulletMovement;
    }

    private void OnDisable()
    {
        PlayerController.LevelFailed += StopBulletMovement;
    }

    // Update is called once per frame
    void Update()
    {
        //Shoot bullet when player is in range
        if (!isChecked && (transform.position.z - player.position.z) < distance)
        {
            isFired = true;
            isChecked = true;
            bullet.gameObject.SetActive(true);
        }

        //Move bullet forward
        if (isFired)
        {
            bullet.Translate(bulletSpeed * Time.deltaTime * Vector3.back);
        }
    }

    //Stop bullet movement
    void StopBulletMovement()
    {
        isFired = false;
    }
}
