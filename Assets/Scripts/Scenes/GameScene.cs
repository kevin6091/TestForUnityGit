using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class GameScene : BaseScene
{
    PlayerController _gamePlayer;
    public PlayerController GamePlayer 
    { 
        get 
        { 
            if (_gamePlayer == null)
            {
                _gamePlayer = GameObject.Find("Player").GetComponent<PlayerController>();
            }

            return _gamePlayer; 
        }
    } 

    private UI_GameScene _sceneUI;
    public UI_GameScene SceneUI 
    { 
        get
        {
            if(_sceneUI == null)
            {
                _sceneUI = Managers.UI.ShowSceneUI<UI_GameScene>();

                Managers.UI.ShowSceneUI<UI_Joystick>("UI_Joystick");
            }

            return _sceneUI;
        }
    }

    public Action<Define.WorldEvents> WorldEventsAction { get; set; } = null;

    [SerializeField] public List<(Define.WorldEvents, int)> WorldEventsList { get; set; }

    protected override void Init()
    {
        base.Init();

        SceneType = Define.Scene.Game;
        Dictionary<int, Data.Stat> dict = Managers.Data.StatDict;

        UI_GameScene sceneUI = SceneUI;

        //  Todo : Refactoring
        //  TestZone
        TestInit();

        Managers.PlayData.SetAutoSave(true, 30f);
        Managers.Upgrade.OnUpgradeHandler -= OnUpgrade;
        Managers.Upgrade.OnUpgradeHandler += OnUpgrade;
        Managers.Event.Unsubscribe(Define.Events.OpeningBusiness, OnOpeningBusiness);
        Managers.Event.Subscribe(Define.Events.OpeningBusiness, OnOpeningBusiness);

        int numEmployee = Managers.PlayData.UpgradeData.EmployeeCountLevel - 1;
        for (int i = 0; i < numEmployee; ++i)
        {
            Managers.Employee.GenerateEmployee();
        }
    }

    public override void Clear()
    {

    }

    //  Todo : Refactoring
    //  TEST Zone
    List<GameObject> customerObjects = new List<GameObject>();
    public void TestInit()
    {
        //Managers.PlayData.InfraData.upgradeLevel = 0;
        //Managers.PlayData.SaveAll();

        //#region Table
        ////GameObject table1 = Managers.Prob.Create(Define.ProbType.Table);
        ////GameObject table2 = Managers.Prob.Create(Define.ProbType.Table);
        ////GameObject table3 = Managers.Prob.Create(Define.ProbType.Table);
        ////GameObject table4 = Managers.Prob.Create(Define.ProbType.Table);
        ////GameObject table5 = Managers.Prob.Create(Define.ProbType.Table);
        ////GameObject table6 = Managers.Prob.Create(Define.ProbType.Table);

        ////table1.transform.position = new Vector3(9f, 0f, 0f);
        ////table2.transform.position = new Vector3(3f, 0f, 0f);
        ////table3.transform.position = new Vector3(6f, 0f, 0f);
        ////table4.transform.position = new Vector3(3f, 0f, -4f);
        ////table5.transform.position = new Vector3(6f, 0f, -4f);
        ////table6.transform.position = new Vector3(9f, 0f, -4f);

        //GameObject upgradeTaskObj = Managers.Resource.Instantiate("UpgradeTask");

        //UpgradeTask upgradeTask = upgradeTaskObj.GetComponent<UpgradeTask>();
        //upgradeTask.Progress.MaxProgress = 2000f;
        //upgradeTask.Progress.ProgressCompleteEvents += CreateTable;
        //upgradeTask.Progress.ProgressDecorator += ProgressDeco;

        //upgradeTask.transform.position = new Vector3(7f, 0f, 0f);

        //#endregion

        //#region Generator
        //GameObject generator1 = Managers.Prob.Create(Define.ProbType.Generator);
        //GameObject generator2 = Managers.Prob.Create(Define.ProbType.Generator);
        //GameObject generator3 = Managers.Prob.Create(Define.ProbType.Generator);

        //generator1.transform.position = new Vector3(0, 0, -2);
        //generator1.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        //generator2.transform.position = new Vector3(0, 0, 0);
        //generator2.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        //generator3.transform.position = new Vector3(0, 0, 2);
        //generator3.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        //#endregion

        //#region GarbageCan
        //GameObject can = Managers.Prob.Create(Define.ProbType.GarbageCan);

        //can.transform.position = new Vector3(15, 0, 0);
        //can.transform.LookAt(can.transform.position + Vector3.right * -1f);
        //#endregion

        //#region Stand
        //GameObject standGameObject1 = Managers.Prob.Create(Define.ProbType.Stand);
        //GameObject standGameObject2 = Managers.Prob.Create(Define.ProbType.Stand);
        //standGameObject1.transform.position = new Vector3(6f, 0f, -10f);
        //standGameObject2.transform.position = new Vector3(6f, 0f, 10f);
        //#endregion

        #region Customer
        GameObject entryPoint = GameObject.Find("@EntryPoint");
        for (int i = 0; i < 14; ++i)
        {
            //  Vector3 pos = new Vector3(UnityEngine.Random.Range(-20f, 20f), 0f, UnityEngine.Random.Range(-20f, 20f));
            Vector3 pos = entryPoint.transform.position;
            GameObject go = Managers.Customer.Create(pos);
            customerObjects.Add(go);
        }
        #endregion

        #region Employee
        for (int i = 0; i < 6; ++i)
        {
            Managers.Employee.GenerateEmployee();
        }
        #endregion
    }

    public void OnOpeningBusiness()
    {
        StartCoroutine(Co_TestMoveToStand());
    }

    public IEnumerator Co_TestMoveToStand()
    {
        yield return new WaitForSeconds(2f);

        while (customerObjects.Count > 0)
        {
            GameObject go = customerObjects.First<GameObject>();
            CustomerController customer = go.GetComponent<CustomerController>();
            StandController nearestStand = Managers.Prob.GetNearestProb(Define.ProbType.Stand, go.transform.position) as StandController;

            if (customer != null &&
                nearestStand != null)
            {
                if (nearestStand.WaitingLine == null)
                {
                    Debug.Log("WaitingLine is null");
                }
                else
                {
                    nearestStand.WaitingLine.Enqueue(customer);
                    customerObjects.Remove(go);
                }
            }

            yield return new WaitForSeconds(2f);
        }
    }

    private void Update() // Test Update
    {
#if DEBUG
        if (Input.GetMouseButtonDown(1))
        {
            WorldEventsAction.Invoke(Define.WorldEvents.DT);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Managers.UI.ShowPopupUI<UI_Popup_UpgradeEmployee>();
        }
#endif
    }

    private void OnUpgrade(Define.UpgradeType type, int level)
    {
        switch (type)
        {
            case Define.UpgradeType.EmployeeCountUpgrade:
                Managers.Employee.GenerateEmployee();
                break;
        }
    }
    
    struct TEST
    {
        int i;
        string s;
        char c;
    }

    private IEnumerator Co_WorldEvents()
    {
        yield return null;

        float accTime = 0.0f;
        accTime += Time.deltaTime;

        foreach((Define.WorldEvents worldEvent, int time) in WorldEventsList)
        {
            //if(accTime % time)
        }

        List<TEST> list = new List<TEST>();

        
    }
}
