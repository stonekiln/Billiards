using TMPro;
using UnityEngine;

public class TextController : MonoBehaviour
{
    /// <summary>
    /// テキストメッシュのオブジェクト
    /// </summary>
    [SerializeField] GameObject textMesh = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //currentInfoの数値を取得し、テキストに表示
        textMesh.GetComponent<TextMeshProUGUI>().text = string.Format("Turn:{0}\nRemaining:{1}\nReset:R\nHide:T\nQuit:Esc", BallController.currentInfo.turn, BallController.currentInfo.ballCount);
        //Tボタンを押すとテキストを非表示にする
        if (Input.GetKeyDown(KeyCode.T))
        {
            Color currentColor = textMesh.GetComponent<TextMeshProUGUI>().color;
            if (currentColor.a == 220)
            {
                currentColor.a = 0;
            }
            else
            {
                currentColor.a = 220;
            }
            textMesh.GetComponent<TextMeshProUGUI>().color = currentColor;
        }
    }
}
