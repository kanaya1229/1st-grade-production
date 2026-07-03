using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // 定義
    delegate void MyDelegateMethod();// 引数なし、戻り値なし
    public delegate void MyPublicDelegateMethod(int i);// 引数int, 戻り値なし

    // 宣言
    MyDelegateMethod dm = default;
    public MyPublicDelegateMethod pdm = default;

    // メソッドの宣言
    void Method1()
    {
        Debug.Log("Method1 called.");
    }

    void Method2(int num)
    {
        Debug.Log(num);
    }

    void Start()
    {
        // デリゲート型変数へのメソッドの追加
        dm += Method1;
        pdm += Method2;

        // 変数に入っているメソッドを呼び出す
        dm();
        pdm(5);

        // デリゲート型変数からメソッドを削除する
        dm -= Method1;
        pdm -= Method2;
    }
}
