using UnityEngine;

public class ThrownItem : MonoBehaviour
{
    public float speed = 5f;
    public float direction = 1f;
    void Start()
    {
        Destroy(gameObject, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyMovement enemy = other.gameObject.GetComponent<EnemyMovement>();
        if (enemy != null)
        {
            enemy.TakeHit(1);
            Destroy(gameObject);
        }
    }
}
