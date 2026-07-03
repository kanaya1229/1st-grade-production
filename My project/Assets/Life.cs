using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Life : MonoBehaviour
{

    float _Life = 100;
    float _MaxLife = 100;
    public Image _gauge;

    public void ChangeLife(float amount)
    {
        float originalLife = _Life / _MaxLife;
        _Life = Mathf.Clamp(_Life + amount, 0,_MaxLife);
        float targetLife = _Life / _MaxLife;
        
        // _gauge.fillAmount = _Life / _MaxLife;

        DOTween.To(() => originalLife,          // 初期値
            life => _gauge.fillAmount = life,   // どの値を変化させるか（各フレーム）
            targetLife,                         // 最終値
            1).SetEase(Ease.Linear);            // 変化の秒数
    }

}
