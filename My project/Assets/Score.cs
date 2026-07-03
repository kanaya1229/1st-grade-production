using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Score : MonoBehaviour
{

    int _score = 0;
    public Text _scoreText;

    public void AddScore(int score)
    {
        int originalScore = _score;
        _score += score;
        int targetScore = _score;

        // 得点を _score から _score + score に連続的に変化させたい
        DOTween.To(() => originalScore,// 初期値
            s =>_scoreText.text = s.ToString("000000"), // 各フレームでやってほしい処理を書く 
            targetScore,// 最終値
            1).SetEase(Ease.Linear);// 変化にかかる秒数

        // _score += score; // _score = _score + score と同じ
        // _scoreText.text = _score.ToString("000000");
    }

    void Start()
    {
        AddScore(0);
    }

    void Update()
    {
        
    }
}
