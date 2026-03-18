using UnityEngine;

public class tama : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 40f; // ’e‚Ì‘¬‚³
    public float lifeTime = 3.0f; // Á‚¦‚é‚Ü‚Å‚ÌŠÔ
    public Transform targetPoint;

    void Start()
    {
        // 1. Rigidbody‚ğæ“¾
        Rigidbody rb = GetComponent<Rigidbody>();
        // 2. Œü‚¢‚Ä‚¢‚é•ûŒü‚É‘¬“x‚ğ—^‚¦‚éi’Ç]‚Í‚¹‚¸“Æ—§‚µ‚Ä”ò‚Ôj
        rb.linearVelocity = transform.forward * speed;

    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
