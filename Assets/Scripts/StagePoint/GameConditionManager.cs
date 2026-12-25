using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameConditionManager : Singleton<GameConditionManager>
{
    [SerializeField] private GameObject winUI;
    public bool stageCleared => winUI.activeSelf;
    [SerializeField] private TextMeshProUGUI hitsTakenText;
    [SerializeField] private TextMeshProUGUI timeRemainingText;
    [SerializeField] private TextMeshProUGUI bonusText;
    [SerializeField] private TextMeshProUGUI totalText;
    [SerializeField] private TextMeshProUGUI ratingText;


    public string stageIndex;
    public int enemyDeathCount = 0;
    public int enemiesToDefeat = 15;

    public int bossDeathCount = 0;
    public int bossesToDefeat = 0;
    private float timer;
    public int hitsTaken;
    // Start is called before the first frame update

    void Start()
    {
       
        enemyDeathCount = 0;
        hitsTaken = 0;
        timer = 3f;
    }

    // Update is called once per frame
    public void AddEnemyDeath()
    {
        enemyDeathCount++;
    }
    public void AddBossDeath()
    {
        bossDeathCount++;
    }
    public void CountHitTaken()
    {
        hitsTaken++;
    }

    private void ShowResult()
    {
        winUI.SetActive(true);

        float totalPoint = 1000;
        GameManager.instance.PauseGame(true);
        //TimeRemainning
        float timeLeft = UI_Timer.instance.GetTime();
        if (timeLeft > 120)
        {
            totalPoint += 1000;
            timeRemainingText.text = ResultLine(FormatTime(timeLeft), true);
        }
        else
        {
            timeRemainingText.text = ResultLine(FormatTime(timeLeft), false);
        }
        //Hit Taken
        if (hitsTaken <= 20)
        {
            totalPoint += 1000;
            hitsTakenText.text = ResultLine(hitsTaken.ToString(), true);
        }
        else
        {
            hitsTakenText.text = ResultLine(hitsTaken.ToString(), false);
        }
        //Bonus
        float bonusPoint = (100 - hitsTaken * 5) + (timeLeft * 3);
        totalPoint += bonusPoint;
        bonusText.text = "<pos=45%><color=#E3A444>" + Mathf.FloorToInt(bonusPoint).ToString("+0;-0;0") + "</color>";
        //Total
        if (totalPoint > StagePoint.instance.GetCurrentPoint(stageIndex))
        {
            StagePoint.instance.ApplyHighestPoint(stageIndex, totalPoint);
            totalText.text = Mathf.FloorToInt(totalPoint) + "<pos=45%><size=60%><color=#E3A444>New best</color></size>";
            SaveManager.instance.SaveGame();
        }
        else
        {
            totalText.text = Mathf.FloorToInt(totalPoint).ToString();
        }
        //Rating
        ratingText.text = GetRating(totalPoint);
    } 

    // Also used by the main menu, so both screens always show the same rating
    // what the player did, then the points it earned
    private static string ResultLine(string _result, bool _passed)
    {
        return _result + "<pos=45%>" + (_passed ? "<color=#E3A444>+1000</color>" : "<color=#A79F95>No bonus</color>");
    }

    private static string FormatTime(float _seconds)
    {
        int seconds = Mathf.FloorToInt(_seconds);
        return seconds / 60 + ":" + (seconds % 60).ToString("00");
    }

    public static string GetRating(float _points)
    {
        if (_points < 2000) return "C";
        if (_points < 2500) return "B";
        if (_points < 3000) return "A";
        if (_points < 3500) return "S";
        return "SS";
    }

    public string GetConditionText()
    {
        if (bossesToDefeat == 0)
        {
            string str = "Defeated " + enemyDeathCount + "/" + enemiesToDefeat;
            return str;
        }
        string str1 = "Boss " + bossDeathCount + "/" + bossesToDefeat;
        return str1;
    }
    void FixedUpdate()
    {
        if ((bossesToDefeat == 0 && enemyDeathCount >= enemiesToDefeat) 
            || (bossesToDefeat != 0 && bossDeathCount >= bossesToDefeat))
        {
            timer = timer - Time.deltaTime;
            if (timer <=0 ) ShowResult();
        }
    }


}
