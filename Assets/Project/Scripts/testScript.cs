using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.Events;

class FlagManager
{
    private SortedDictionary<string,bool> flagList =new SortedDictionary<string,bool>();

    public void add(string key,bool keyValue=false){
        if(!flagList.ContainsKey(key)){
            flagList[key]=keyValue;
        }
        else{
            Debug.LogWarning(key+"already exists in the dictionary.");
        }
    }
    
    //bool CheckFlag(int Flag){

    //}
}

public class testScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}