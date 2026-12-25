using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_MainMenu : MonoBehaviour
{
    [SerializeField] private string sceneName = "MainScene";
    [SerializeField] private GameObject selectStageUI;
    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private GameObject tutorialMenuUI;
    [SerializeField] private GameObject clearDataUI;
    [SerializeField] UI_FadeScreen fadeScreen;



    [SerializeField] private TextMeshProUGUI stage1;
    [SerializeField] private TextMeshProUGUI stage2;
    [SerializeField] private TextMeshProUGUI stage3;
    [SerializeField] private TextMeshProUGUI stage4;
    [SerializeField] private TextMeshProUGUI stage5;
    private void Start()
    {
        selectStageUI.SetActive(false);
        tutorialMenuUI.SetActive(false);
        mainMenuUI.SetActive(true);
        clearDataUI.SetActive(false);
        LoadStagePoints();
    }

    private void Update()
    {
        if (!GameInput.GetDown(GameAction.Pause))
            return;

        if (clearDataUI.activeSelf)
            KeepData();
        else if (!mainMenuUI.activeSelf)
            Back();
    }

    // Only asks, EraseAllData is what deletes the progress
    public void ClearData() => clearDataUI.SetActive(true);

    public void KeepData() => clearDataUI.SetActive(false);

    public void EraseAllData()
    {
        SaveManager.instance.DeleteSavedData();
        LoadStagePoints();
        clearDataUI.SetActive(false);
    }

    private string GetIndex(float x)
    {
        return GameConditionManager.GetRating(x);
    }

    private string GetPoint(float x)
    {
        if (x == 0)
            return "<color=#A79F95>Not cleared</color>";

        return Mathf.FloorToInt(x) + "   <color=#E3A444>" + GetIndex(x) + "</color>";
    }
    private void LoadStagePoints()
    {
        SaveManager.instance.FindAndLoad();

        stage1.text = GetPoint(StagePoint.instance.GetCurrentPoint("stage1"));

        stage2.text = GetPoint(StagePoint.instance.GetCurrentPoint("stage2"));
        stage3.text = GetPoint(StagePoint.instance.GetCurrentPoint("stage3"));
        stage4.text = GetPoint(StagePoint.instance.GetCurrentPoint("stage4"));
        stage5.text = GetPoint(StagePoint.instance.GetCurrentPoint("stage5"));

    }
    public void ExitGame()
    {
        Debug.Log("Exit game");
        Application.Quit();
    }

    public void SelectStage()
    {
        selectStageUI.SetActive(true);
        mainMenuUI.SetActive(false);
        tutorialMenuUI.SetActive(false);
    }
    public void Back()
    {
        selectStageUI.SetActive(false);
        tutorialMenuUI.SetActive(false);
        mainMenuUI.SetActive(true);
    }
    public void Tutorial()
    {
        selectStageUI.SetActive(false);
        tutorialMenuUI.SetActive(true);
        mainMenuUI.SetActive(false);
    }
    public void Stage1()
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    public void Stage2()
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }
    public void Stage3()
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(3);
    }
    public void Stage4()
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(4);
    }
    public void Stage5()
    {
        SaveManager.instance.SaveGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(5);
    }

    IEnumerator LoadSceneWithFadeEffect(float _delay)
    {
        fadeScreen.FadeOut();

        yield return new WaitForSeconds(_delay);

        SceneManager.LoadScene(sceneName);
    }
}
