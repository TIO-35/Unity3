using UnityEngine;

public class tama : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 40f; // ’e‚Ì‘¬‚³
    public float lifeTime = 3.0f; // Á‚¦‚é‚Ü‚Å‚ÌŠÔ
    public Transform targetPoint;
    public float Tim = 1.0f;

    private float timer = 0f;
    private bool isFired = false;
    private Rigidbody rb;

    void Start()
    {
        // 1. Rigidbody‚ğæ“¾
        rb = GetComponent<Rigidbody>();
        // 2. Œü‚¢‚Ä‚¢‚é•ûŒü‚É‘¬“x‚ğ—^‚¦‚éi’Ç]‚Í‚¹‚¸“Æ—§‚µ‚Ä”ò‚Ôj
        //rb.linearVelocity = transform.forward * speed;
        rb.useGravity = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (!isFired)
        {
            // --- y—\”õ“®ìF’Ç]z ---
            if (targetPoint != null)
            {
                transform.position = targetPoint.position;
                transform.rotation = targetPoint.rotation;
            }

            timer += Time.deltaTime;
            if (timer >= Tim)
            {
                Fire(); // w’èŠÔŒo‚Á‚½‚ç”­Ë
            }
        }
    }
    void Fire()
    {
        isFired = true;
        // ’Ç]‚ğ‚â‚ß‚ÄA‘O•û‚É”ò‚Î‚·
        rb.linearVelocity = transform.forward * speed;

        // 3•bŒã‚ÉÁ‹
        //Destroy(gameObject, 3.0f);
    }
}
