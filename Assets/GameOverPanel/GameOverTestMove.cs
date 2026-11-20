using UnityEngine;

public class GameOverTestMove : MonoBehaviour
{
    //プレイヤーの速度を指定する
   public float _playerSpeed = 0.01f;
 
    // Update is called once per frame
    void Update()
    {
        //WASDで指定された座標内を移動する
        if (Input.GetKey(KeyCode.W) && transform.position.y < 4.5f)
        {
            transform.Translate(0, _playerSpeed, 0);
        }
        if (Input.GetKey(KeyCode.A) && transform.position.x > -8.85f)
        {
            transform.Translate(-_playerSpeed, 0, 0);
        }
        if (Input.GetKey(KeyCode.S) && transform.position.y > -4.65f)
        {
            transform.Translate(0, -_playerSpeed, 0);
        }  
        if (Input.GetKey(KeyCode.D) && transform.position.x < 8.85f)
        {
            transform.Translate(_playerSpeed, 0, 0);
        }
    }
}