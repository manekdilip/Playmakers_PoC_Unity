using UnityEngine;

public class EnemySlice : MonoBehaviour
{
    //Apply physics to the sliced enemy part
    public void ApplyPhysics(Transform sword)
    {
        transform.SetParent(null);
        GetComponent<Animator>().enabled = false;

        Rigidbody rb1 = gameObject.AddComponent<Rigidbody>();
        rb1.mass = 2f;

        GameObject childObj = transform.GetChild(0).gameObject;
        childObj.layer = LayerMask.NameToLayer("Enemy");
        childObj.AddComponent<BoxCollider>();

        //Apply force away from sword with some randomness
        Vector3 forceDir = (transform.position - sword.position).normalized;
        forceDir += (Vector3.forward * Random.Range(0.1f, 0.5f)) + (Vector3.up * Random.Range(0.5f, 1.2f) + (Vector3.forward * Random.Range(0.1f, 0.5f))); // add some upward and forward force
        float forceStrength = 150f;

        rb1.AddForce(forceDir.normalized * forceStrength, ForceMode.Impulse);
        Destroy(gameObject, 5f);
    }
}
