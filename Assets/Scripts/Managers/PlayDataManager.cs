using Data;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class PlayDataManager : BaseManager
{
    PlayData _playData = new PlayData();

    public Resource ResourceData { get { return _playData.Resource; } }
    public Infra InfraData { get { return _playData.Infra; } }
    public Upgrade UpgradeData { get { return _playData.Upgrade; } }
    public MissionClear MissionClear { get { return _playData.MissionClear; } }

    public void AddClearMission(string missionTag)
    {
        if(IsClearedMission(missionTag))
        {
            return;
        }

        string[] newArr = new string[MissionClear.clearMissions.Length + 1];
        for(int i = 0; i < MissionClear.clearMissions.Length; ++i)
        {
            newArr[i] = MissionClear.clearMissions[i];
        }

        newArr[MissionClear.clearMissions.Length] = missionTag;
        MissionClear.clearMissions = newArr;
    }

    public bool IsClearedMission(string missionTag)
    {
        return MissionClear.clearMissions.Contains<string>(missionTag);
    }


    public override void Init()
    {
        base.Init();

        LoadAll();
    }

    public void SetAutoSave(bool autoSave, float time)
    {
        if(autoSave)
        {
            CoroutineHelper.MyStartCoroutine(this, Co_AutoSave(time), false);
        }
        else
        {
            CoroutineHelper.MyStopCoroutine(this, Co_AutoSave(time));
        }
    }

    public void SaveAll()
    {
        SaveUpgradeData();
        SaveResourceData();
        SaveInfraData();
        SaveMissionClearData();
    }

    public void SaveUpgradeData()
    {
        SaveJson<Upgrade>("UpgradeData", _playData.Upgrade);
    }

    public void SaveResourceData()
    {
        SaveJson<Resource>("ResourceData", _playData.Resource);
    }

    public void SaveInfraData()
    {
        SaveJson<Infra>("InfraData", _playData.Infra);
    }

    public void SaveMissionClearData()
    {
        SaveJson<MissionClear>("MissionClearData", _playData.MissionClear);
    }

    public void LoadAll()
    {
        LoadUpgradeData();
        LoadInfraData();
        LoadResourceData();
        LoadMissionClearData();
    }

    public void LoadUpgradeData()
    {
        _playData.Upgrade = LoadJson<Data.Upgrade>("UpgradeData");
    }

    public void LoadInfraData()
    {
        _playData.Infra = LoadJson<Data.Infra>("InfraData");
    }

    public void LoadResourceData()
    {
        _playData.Resource = LoadJson<Data.Resource>("ResourceData");
    }

    public void LoadMissionClearData()
    {
        _playData.MissionClear = LoadJson<Data.MissionClear>("MissionClearData");
    }

    private void SaveJson<T>(string fileName, T data)
    {
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + $"/{fileName}.json", json);
    }

    public Loader LoadJson<Loader>(string fileName)
    {
        string path = Application.persistentDataPath + $"/{fileName}.json";

        //  if (File.Exists(path))
        if (false)
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<Loader>(json);
        }

        else
        {
            Debug.LogWarning($"파일을 찾을 수 없습니다: {path}");

            TextAsset textAsset = Resources.Load<TextAsset>($"DefaultPlayData/{fileName}");
            return JsonUtility.FromJson<Loader>(textAsset.text);
        }
    }

    private IEnumerator Co_AutoSave(float time)
    {
        while(true)
        {
            SaveAll();
            yield return new WaitForSeconds(time);
        }
    }
}
