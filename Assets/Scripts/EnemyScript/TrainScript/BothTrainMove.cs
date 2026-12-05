using UnityEngine;
using Unity.VisualScripting;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
public class BothTrainMove : MonoBehaviour
{
    //電車の動作に使用する変数
    private float MoveSpeed    = 4.0f;
    private float Initvelocity = 6.0f;
    [SerializeField] private Vector3 TrainDir;
    private Rigidbody rb;

    //矢印を点滅させるための宣言
    private GameObject LeftArrow;
  　private GameObject RightArrow;

    private Quaternion ForwardDir = Quaternion.identity;
    void Start()
    {
        Initlialize();
    }

    void Initlialize()
    {
        LeftArrow = GameObject.Find("LeftArrow");
        RightArrow = GameObject.Find("RightArrow");
    
    }

    public void TrainMove()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(TrainDir * Initvelocity * MoveSpeed);
    }



    //電車が進行方向を変更する処理
    private void OnTriggerEnter(Collider other)
    {


       // Debug.Log("当たった相手: " + other.name + " / ルート名: " + other.transform.root.name + " / ルートのタグ: " + other.transform.root.tag);

        if (other.transform.root.CompareTag("train"))
        {
            TrainDir = Vector3.forward;
            transform.rotation = ForwardDir;
            RightArrow.GetComponent<ArrowFlashing>().StopBlinking();
            Debug.Log("ThirdTrainが向きを変更しました");
        }

        if (other.transform.root.CompareTag("SecondTrain"))
        {
            TrainDir = Vector3.forward;
            transform.rotation = ForwardDir;
            LeftArrow.GetComponent<ArrowFlashing>().StopBlinking();

        }
    }

}
