using UnityEngine;
using UnityEngine.SceneManagement;

public class Wall : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float maxSpeed = 15f;
    public float maxTime = 5f;   // TimeCounter と同じ値


    void Start()
    {
        Destroy(gameObject, 3f); // 3秒後に自動削除
    }

    // Update is called once per frame
    void Update()
    {
        float speed = Mathf.Lerp(moveSpeed, maxSpeed, 1);

        // プレイヤー方向へ動く（Zマイナス方向）
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime, Space.World);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene("GameEnd");
        }
    }
}
