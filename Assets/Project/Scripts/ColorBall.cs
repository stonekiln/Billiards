using System;
using UnityEngine;

public class ColorBall : BallBase
{
    /// <summary>
    /// ボールの位置を記録する変数
    /// </summary>
    Vector3 defaultPosition = new();
    /// <summary>
    /// ボールのリジッドボディ
    /// </summary>
    Rigidbody ballRigid = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //変数の初期化
        defaultPosition = transform.localPosition;
        ballRigid = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// ゲームのリセットを行う際のメソッド
    /// </summary>
    public void Reset()
    {
        ballRigid.isKinematic = true;
        gameObject.SetActive(true);
        holeFlag = false;
        transform.localPosition = defaultPosition;
        ballRigid.isKinematic = false;
    }
}
