using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameScene : BaseScene
{
    public PlayerController GamePlayer { get; private set; } = null;

    protected override void Init()
    {
        base.Init();

        SceneType = Define.Scene.Game;
        Dictionary<int, Data.Stat> dict = Managers.Data.StatDict;

        gameObject.GetOrAddComponent<CursorController>();

        //  Todo : Refactoring
        //  TestZone
        TestInit();
        StartCoroutine(Co_TestMoveToStand());

        GamePlayer = GameObject.Find("Player").GetComponent<PlayerController>();

        Managers.PlayData.SetAutoSave(true, 30f);
        Managers.UI.ShowSceneUI<UI_GameScene>();
    }

    public override void Clear()
    {

    }

    //  Todo : Refactoring
    //  TEST Zone
    List<GameObject> customerObjects = new List<GameObject>();
    public void TestInit()
    {
        #region Table
        //GameObject table1 = Managers.Prob.Create(Define.ProbType.Table);
        //GameObject table2 = Managers.Prob.Create(Define.ProbType.Table);
        //GameObject table3 = Managers.Prob.Create(Define.ProbType.Table);
        //GameObject table4 = Managers.Prob.Create(Define.ProbType.Table);
        //GameObject table5 = Managers.Prob.Create(Define.ProbType.Table);
        //GameObject table6 = Managers.Prob.Create(Define.ProbType.Table);

        //table1.transform.position = new Vector3(9f, 0f, 0f);
        //table2.transform.position = new Vector3(3f, 0f, 0f);
        //table3.transform.position = new Vector3(6f, 0f, 0f);
        //table4.transform.position = new Vector3(3f, 0f, -4f);
        //table5.transform.position = new Vector3(6f, 0f, -4f);
        //table6.transform.position = new Vector3(9f, 0f, -4f);

        GameObject upgradeTaskObj = Managers.Resource.Instantiate("UpgradeTask");

        UpgradeTask upgradeTask = upgradeTaskObj.GetComponent<UpgradeTask>();
        upgradeTask.Progress.MaxProgress = 2000f;
        upgradeTask.Progress.ProgressCompleteEvents += CreateTable;
        upgradeTask.Progress.ProgressDecorator += ProgressDeco;

        upgradeTask.transform.position = new Vector3(7f, 0f, 0f);

        #endregion

        #region Generator
        GameObject generator1 = Managers.Prob.Create(Define.ProbType.Generator);
        GameObject generator2 = Managers.Prob.Create(Define.ProbType.Generator);
        GameObject generator3 = Managers.Prob.Create(Define.ProbType.Generator);

        generator1.transform.position = new Vector3(0, 0, -2);
        generator1.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        generator2.transform.position = new Vector3(0, 0, 0);
        generator2.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        generator3.transform.position = new Vector3(0, 0, 2);
        generator3.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        #endregion

        #region GarbageCan
        GameObject can = Managers.Prob.Create(Define.ProbType.GarbageCan);

        can.transform.position = new Vector3(15, 0, 0);
        can.transform.LookAt(can.transform.position + Vector3.right * -1f);
        #endregion

        #region Stand
        GameObject standGameObject1 = Managers.Prob.Create(Define.ProbType.Stand);
        GameObject standGameObject2 = Managers.Prob.Create(Define.ProbType.Stand);
        standGameObject1.transform.position = new Vector3(6f, 0f, -10f);
        standGameObject2.transform.position = new Vector3(6f, 0f, 10f);
        #endregion

        #region Customer
        for (int i = 0; i < 30; ++i)
        {
            Vector3 pos = new Vector3(Random.Range(-20f, 20f), 0f, Random.Range(-20f, 20f));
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

    bool ProgressDeco(Progress progress)
    {
        int curMoney = Managers.PlayData.ResourceData.Money;
        int curProgress = (int)Mathf.Ceil(progress.ProgressPerSec * Time.deltaTime * progress.MaxProgress);

        if(curMoney < curProgress)
        {
            return false;
        }

        Item money = Managers.Item.Create(Define.ItemType.Money);
        money.transform.position = GamePlayer.transform.position;

        StartCoroutine(Util.Co_MoveParabolic(money.gameObject, progress.transform, 0.1f));
        Managers.Item.Destoy(money.gameObject, 0.1f);

        Managers.PlayData.ResourceData.Money -= curProgress;
        Managers.Event.TriggerEvent(Define.Events.MoneyGain);

        return true;
    }

    void CreateTable(Progress progress)
    {
        GameObject gameObject = Managers.Prob.Create(Define.ProbType.Table);
        gameObject.transform.position = progress.transform.position;
        gameObject.transform.position += new Vector3(2f, 0f, 0f);

        StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, Vector3.zero, gameObject.transform.localScale * 1.5f, gameObject.transform.localScale, 0.5f));

        progress.ProgressCompleteEvents -= CreateTable;
        progress.ProgressDecorator -= ProgressDeco;
    }

    public IEnumerator Co_TestMoveToStand()
    {
        yield return null;

        for (int i = 0; i < customerObjects.Count; ++i)
        {
            GameObject go = customerObjects[i];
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
                }
            }

            yield return new WaitForSeconds(2f);
        }
    }
}
