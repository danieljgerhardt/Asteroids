using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public GameObject deathExplosion;
    public int pointValue;
    public AudioClip deathKnell;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointValue = 10;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Die()
    {
        // Destroy removes the gameObject from the scene and
        // marks it for garbage collection
        AudioSource.PlayClipAtPoint(deathKnell,
        gameObject.transform.position);
        Instantiate(deathExplosion, gameObject.transform.position,
        Quaternion.AngleAxis(-90, Vector3.right));
        GameObject obj = GameObject.Find("GlobalObject");
        Global g = obj.GetComponent<Global>();
        g.score += pointValue;
        Destroy(gameObject);
    }
}
