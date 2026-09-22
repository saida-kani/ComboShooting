using UnityEngine;

public class PlayerCollisionTest : MonoBehaviour
{
    //敵と接触したときにログを出す
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("被弾しました！");
        }
    }
}