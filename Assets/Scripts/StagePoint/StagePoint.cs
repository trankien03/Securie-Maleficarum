using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class StagePoint : Singleton<StagePoint>, ISaveManager
{
    [SerializeField] public string stageID;
    [SerializeField] public int numberOfStages = 5;

    public SerializableDictionary<string, float> highestPointDictionary;
    public void LoadData(GameData _data)
    {
        if (_data.highgestPoint == null || _data.highgestPoint.Count < numberOfStages)
        {
            highestPointDictionary = new SerializableDictionary<string, float>();
            for (int i = 0; i<numberOfStages; i++)
            {
                highestPointDictionary.Add("stage" + (i + 1), 0f);
            }
        }
        else
        {
            highestPointDictionary = new SerializableDictionary<string, float>();
            foreach (KeyValuePair<string, float> pair in _data.highgestPoint)
            {
                highestPointDictionary.Add(pair.Key, pair.Value);
            }
        }
        //throw new System.NotImplementedException();
    }
    public void SaveData(ref GameData _data)
    {
        _data.highgestPoint.Clear();
        //throw new System.NotImplementedException();
        foreach (KeyValuePair<string, float> pair in highestPointDictionary) 
        {
            _data.highgestPoint.Add(pair.Key, pair.Value);
        }
    }
    // Start is called before the first frame update
    void Start()
    {

    }


    public bool ApplyHighestPoint(string _stageID, float _newScore)
    {
        if (_newScore <= highestPointDictionary[_stageID]) return false;
        highestPointDictionary[_stageID] = _newScore;
        return true;
    }

    public float GetCurrentPoint(string _stageID)
    {
        return highestPointDictionary[_stageID];
    }
}
