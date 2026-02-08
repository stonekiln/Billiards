using TMPro;
using UnityEngine;

public class Hole : MonoBehaviour
{
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {

  }

  // Update is called once per frame
  void Update()
  {

  }

  //ボールが穴に入った時にフラグを立てる
  void OnTriggerEnter(Collider other)
  {
    if (other.GetComponent<BallBase>())
    {
      other.GetComponent<BallBase>().holeFlag = true;
    }
  }
  //ボールが穴から出た時にtableがtrueならそのままフラグを下げてなにもしない
  //tableもfalseなら完全にボールが外に出た判定になりボールを非表示にする
  void OnTriggerExit(Collider other)
  {
    if (other.GetComponent<BallBase>())
    {
      if(other.GetComponent<BallBase>().tableFlag){
        other.GetComponent<BallBase>().holeFlag = false;
      }
      else{
        other.gameObject.SetActive(false);
      }
    }
  }
}
