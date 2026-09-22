using UnityEngine;

public class PlayerMove : MonoBehaviour
{
   public float _playerSpeed = 0.01f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
