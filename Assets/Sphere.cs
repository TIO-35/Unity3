using UnityEngine;
using UnityEngine.SceneManagement;

public class Sphere : MonoBehaviour
{
    int life = 5;
    float lastDamageTime; // 最後にダメージを受けた時間
    float damageInterval = 0.2f;
    public HealthUI1 healthUI;
    public GameObject bulletPrefab; // 飛ばす弾のプレハブ
    public Transform firePoint;
    public float fireRate = 3.0f;   // 何秒に一発撃つか

    private float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public Transform target; // 追いかける対象（Playerなど）をインスペクターで入れる
                             //public float speed = 50.0f;
    public string nextSceneName = "Winscene"; // 遷移先のシーン名

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        // 1. ターゲットの方を向く
        transform.LookAt(target);

        // 2. 前方に移動する
        transform.Translate(0.0f, 0.0f, 0.06f);

        // オブジェクトのY座標がしきい値を下回ったら
       

        if (life==0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(nextSceneName);
        }
        healthUI.UpdateHealth(life);
        timer += Time.deltaTime;

        // 2. タイマーが設定した「fireRate」を超えたら発射
        if (timer >= fireRate)
        {
            ShootBullet();
            timer = 0f; // タイマーをリセットして次のカウント開始
        }
    }
    void ShootBullet()
    {
        // 弾を生成（発射口の位置と向きをコピー）
        // 生成した瞬間、弾側のStart関数が走って飛んでいきます
        GameObject bullet= Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        tama bulletScript = bullet.GetComponent<tama>();
        if (bulletScript != null)
        {
            bulletScript.targetPoint = firePoint;
        }
        Destroy(bullet, 1.5f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time > lastDamageTime + damageInterval)
            {
                // 相手の名前をログに表示
                lastDamageTime = Time.time;
                transform.Translate(0.0f, 0.0f, -20.0f);
                life--;
                
            }
           
               
            
        }


    }

}
