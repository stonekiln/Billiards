using UnityEngine;
using UnityEngine.SceneManagement;

public class Table : MonoBehaviour
{
    /// <summary>
    /// mainBallのオブジェクト
    /// </summary>
    [SerializeField] GameObject MainBall = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //setActiveがfalseになると反応しなくなるので、こちらでExecuteResetを発動させる
        if (Input.GetKeyDown(KeyCode.R))
        {
            MainBall.GetComponent<BallController>().ExecuteReset();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }

    //tableにボールが置かれるとフラグを立てる
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<BallBase>())
        {
            collision.gameObject.GetComponent<BallBase>().tableFlag = true;
        }
    }
    //tableにボールがなくなるとフラグを下げる
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.GetComponent<BallBase>())
        {
            collision.gameObject.GetComponent<BallBase>().tableFlag = false;
        }
    }
}
