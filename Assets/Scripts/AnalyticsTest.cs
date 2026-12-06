using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class AnalyticsTest : MonoBehaviour {
    public List<AnalyticsData> data;
    public static AnalyticsTest Instance { get; private set;}
    private string fileName;

    void Awake() 
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(this);
            return;
        }

        Instance = this;
        data = new List<AnalyticsData>();
        fileName = "/analytics_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
    }

    void Update(){
        if (Input.GetKeyDown(KeyCode.Q)){
            Save();
        }
    }

    void OnApplicationQuit()
    {
        Save();
    }

    public void AddAnalytics(string sender, string track, string value)
    {
        AnalyticsData d = new AnalyticsData(Time.time, sender, track, value);
        Debug.Log("Send: " + d.sender + ", Track: " + d.track + ", Value: " + d.value);
        data.Add(d);
    }

    public void Save()
    {
        AnalyticsFile f = new AnalyticsFile();
        f.data = data.ToArray();
        string json = JsonUtility.ToJson(f, true);
        SaveFile(json);
    }

    void SaveFile(string text)
    {
        string path = Application.dataPath + fileName;
        Debug.Log("Arquivo salvo em: " + path);
        File.WriteAllText(path, text);
    }
}
