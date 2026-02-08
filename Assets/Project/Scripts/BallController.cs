using System;
using System.Collections.Generic;
using UnityEngine;

///<summary>
///ボールのクラスに共通するフィールドを事前に書き込んで継承するためのクラス
///</summary>
public class BallBase : MonoBehaviour
{
    /// <summary>
    /// フラグの数値
    /// </summary>
    [Flags]
    enum FlagList
    {
        Hole = 0b0001,
        Table = 0b0010
    }
    /// <summary>
    /// 穴にボールが入っているかどうかのフラグ
    /// </summary>
    public bool holeFlag = false;
    /// <summary>
    /// ボールが床に接触しているかどうかのフラグ
    /// </summary>
    public bool tableFlag = false;
    /// <summary>
    /// holeFlagとtableFlagの論理和の値
    /// </summary>
    public int ColliderFlag
    {
        get
        {
            int flagValue = 0;
            if (holeFlag) flagValue += (int)FlagList.Hole;
            if (tableFlag) flagValue += (int)FlagList.Table;
            return flagValue;
        }
    }
}

/// <summary>
/// ゲーム進行に必要なステータス数値を管理するクラス
/// </summary>
public class Information
{
    /// <summary>
    /// 場に残っているボールの個数
    /// </summary>
    public int ballCount = 9;
    /// <summary>
    /// 経過ターン数
    /// </summary>
    public int turn = 1;
    /// <summary>
    /// ボール打ち終わりのフラグ
    /// </summary>
    public bool turnEndFlag = false;
    /// <summary>
    /// AddForceで速度が上がる前にボールがストップした判定になることを防ぐためのフラグ
    /// </summary>
    public bool stiffness = false;
    /// <summary>
    /// 場に残ったボールの数を数えるメソッド
    /// </summary>
    /// <param name="balls">インスペクター上でオブジェクトを割り当て、リスト化したものを渡す</param>
    /// <returns>残りボール個数</returns>
    public int BallCounter(List<ColorBall> balls)
    {
        int count = 0;
        foreach (ColorBall ball in balls)
        {
            count += ball.gameObject.activeSelf ? 1 : 0;
        }
        return count;
    }
    /// <summary>
    /// 各種数値のリセットを行うためのメソッド
    /// </summary>
    public void FlagReset()
    {
        ballCount = 9;
        turn = 1;
        turnEndFlag = false;
        stiffness = false;
    }
}

/// <summary>
/// MainBallに割り当てるクラス
/// </summary>
public class BallController : BallBase
{
    /// <summary>
    /// フェーザ形式でボールの撃ちだす強さと方向を決める
    /// </summary>
    [Serializable]
    class Phasor
    {
        /// <summary>
        /// 半径
        /// </summary>
        [NonSerialized] public float radius = 0f;
        /// <summary>
        /// 角度
        /// </summary>
        /// /// <remarks>
        /// (度数法)
        /// </remarks>
        [NonSerialized] public float degree = 0f;
        /// <summary>
        /// 矢印の長さの最大値
        /// </summary>
        public float radiusLimit = 0.8f;
        /// <summary>
        /// 矢印の長さの最小値
        /// </summary>
        public float radiusLowest = 0.1f;
        /// <summary>
        /// 矢印の長さの増加量を制御する数値
        /// </summary>
        /// <remarks>
        /// (値が大きい程増加量が小さくなる)
        /// </remarks>
        public float radiusDecay = 400f;
        /// <summary>
        /// 二つの地点の絶対値と角度を計算するメソッド
        /// </summary>
        /// <param name="position1">1つ目の位置</param>
        /// <param name="position2">2つ目の位置</param>
        public void Calculation(Vector3 position1, Vector3 position2)
        {
            radius = (Mathf.Sqrt(Mathf.Pow(position1.x - position2.x, 2) + Mathf.Pow(position1.y - position2.y, 2)) / radiusDecay) > radiusLimit ? radiusLimit : (Mathf.Sqrt(Mathf.Pow(position1.x - position2.x, 2) + Mathf.Pow(position1.y - position2.y, 2)) / radiusDecay);
            degree = Mathf.Atan2(position1.x - position2.x, position1.y - position2.y) * Mathf.Rad2Deg;
        }
    }
    /// <summary>
    /// 矢印の色を長さによって変化させるためのクラス
    /// </summary>
    [Serializable]
    class Arrow
    {
        /// <summary>
        /// インスペクターから矢印のマテリアルを割り当てる
        /// </summary>
        public Material material = null;
        /// <summary>
        /// 矢印の色
        /// </summary>
        public Color color = new Vector4(255, 255, 255);
        /// <summary>
        /// 矢印の色を計算するメソッド
        /// </summary>
        /// <param name="value">矢印の長さ</param>
        public void SetColor(float value)
        {
            color = new Vector4(0.4f + 0.6f * value, 1 - 0.9f * value, 0);
            material.color = color;
        }
    }
    /// <summary>
    /// mainBallのオブジェクト
    /// </summary>
    [SerializeField] GameObject mainBall = null;
    /// <summary>
    /// arrowのトランスフォーム
    /// </summary>
    [SerializeField] Transform arrow = null;
    /// <summary>
    /// arrowの色に関するクラス
    /// </summary>
    [SerializeField] Arrow arrowColor = new();
    /// <summary>
    /// AddForceの数値を決めるために矢印の長さに係る係数項
    /// </summary>
    [SerializeField] float powerCoefficient = 1000f;
    /// <summary>
    /// 矢印をフェーザ表示で管理するためのクラス
    /// </summary>
    [SerializeField] Phasor phasor = new();
    /// <summary>
    /// ColorBallのリスト
    /// </summary>
    [SerializeField] List<ColorBall> nineBalls = new();
    /// <summary>
    /// mainBallのリジッドボディ
    /// </summary>
    Rigidbody mainRigid = null;
    /// <summary>
    /// クリックし始めのマウスの位置
    /// </summary>
    Vector3 mouseInitialPosition = new();
    /// <summary>
    /// ボールの初期位置
    /// </summary>
    Vector3 ballDefaultPosition = new();
    /// <summary>
    /// 現在のゲームステータス
    /// </summary>
    public static Information currentInfo = new();

    /// <summary>
    /// Start is called once before the first execution of Update after the MonoBehaviour is created
    /// </summary>
    void Start()
    {
        mainRigid = mainBall.GetComponent<Rigidbody>();
        ballDefaultPosition = mainBall.transform.localPosition;
        arrow.gameObject.SetActive(false);
        arrow.localScale = new Vector3(1, 1, 0);
    }

    /// <summary>
    /// Update is called once per frame
    /// </summary>
    void Update()
    {
        //ボールが止まっている場合のみ受け付ける
        //ドモルガンよりどちらもfalseだった場合にtrueになる
        if (!(currentInfo.turnEndFlag || currentInfo.stiffness))
        {
            if (Input.GetMouseButtonDown(0))
            {
                //クリックし始めの位置を記録し、矢印を表示し始める
                mouseInitialPosition = Input.mousePosition;
                arrow.gameObject.SetActive(true);
            }
            if (Input.GetMouseButton(0))
            {
                //クリックをホールドしている間初期位置と現在地で半径と角度を計算し、arrowオブジェクトに反映する
                phasor.Calculation(Input.mousePosition, mouseInitialPosition);
                arrow.localScale = new Vector3(1, 1, phasor.radius);
                arrow.rotation = Quaternion.Euler(0, phasor.degree, 0);
                arrowColor.SetColor(phasor.radius / phasor.radiusLimit);
            }
            if (Input.GetMouseButtonUp(0) && arrow.gameObject.activeSelf)
            {
                //半径と角度よりAddForceでボールを撃ちだす
                phasor.Calculation(Input.mousePosition, mouseInitialPosition);
                if (phasor.radius > phasor.radiusLowest)
                {
                    arrow.localScale = new Vector3(1, 1, phasor.radius);
                    arrow.rotation = Quaternion.Euler(0, phasor.degree, 0);
                    mainRigid.AddForce(powerCoefficient * phasor.radius * new Vector3(-Mathf.Sin(phasor.degree * Mathf.Deg2Rad), 0, -Mathf.Cos(phasor.degree * Mathf.Deg2Rad)));
                    //打ち終わりのフラグに変更する
                    currentInfo.turnEndFlag = true;
                    currentInfo.stiffness = true;
                }
                //矢印を隠す
                arrow.localScale = new Vector3(1, 1, 0);
                arrow.gameObject.SetActive(false);
            }
            //右クリックでキャンセル
            if (Input.GetMouseButtonDown(1))
            {
                arrow.localScale = new Vector3(1, 1, 0);
                arrow.gameObject.SetActive(false);
            }
        }

        //撃ち終わり速度が上がりきるまで待つ
        if (currentInfo.turnEndFlag && !currentInfo.stiffness)
        {
            //全ての速度が0.05以下になるまで監視する
            currentInfo.ballCount = currentInfo.BallCounter(nineBalls);
            bool stopFlag = mainRigid.linearVelocity.magnitude < 0.05;
            foreach (ColorBall ball in nineBalls)
            {
                stopFlag = stopFlag && (!ball.gameObject.activeSelf || (ball.GetComponent<Rigidbody>().linearVelocity.magnitude < 0.05));
            }
            //止まった判定になるとisKinematicを一旦trueにし全てのボールの演算を完全に止める
            if (stopFlag)
            {
                mainRigid.isKinematic = true;
                mainRigid.isKinematic = false;
                foreach (ColorBall ball in nineBalls)
                {
                    ball.GetComponent<Rigidbody>().isKinematic = true;
                    ball.GetComponent<Rigidbody>().isKinematic = false;
                }
                currentInfo.turnEndFlag = false;
                //ターンを追加しておく
                currentInfo.turn++;
            }
        }

        //AddForceで速度が上がりきるまでフラグを立てておく
        if (currentInfo.stiffness)
        {
            if (mainRigid.linearVelocity.magnitude > 0.1)
            {
                currentInfo.stiffness = false;
            }
        }
    }

    //詰んだときのためにゲームのリセットを行うメソッド
    public void ExecuteReset()
    {
        currentInfo.FlagReset();
        mainRigid.isKinematic = true;
        mainBall.SetActive(true);
        holeFlag = false;
        mainBall.transform.localPosition = ballDefaultPosition;
        foreach (ColorBall ball in nineBalls)
        {
            ball.Reset();
        }
        mainRigid.isKinematic = false;
    }
}
