using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MoneyController : MonoBehaviour
{
    public int HavingMoneyValue; //所持金

    public Text HavingMoneyValueTextUI;
    public Canvas MoneyControlCanvas;
    void Update(){
        HavingMoneyValueTextUI.text = HavingMoneyValue.ToString();
    }

    public void MoneyUIShowOrHide(bool show){
        if(show){
            MoneyControlCanvas.gameObject.SetActive(true);
        }else{
            MoneyControlCanvas.gameObject.SetActive(false);
        }
    }
    public bool MoneyIncrease(int money){
        HavingMoneyValue += money;
        return true;
    }


    public bool MoneyDecrease(int money){
        if(HavingMoneyValue != 0){
            float pay_money_having_money = HavingMoneyValue - money;
            if(pay_money_having_money > 0){
                HavingMoneyValue -= money;
                return true;
            }
        }
        return false;
    }



}
