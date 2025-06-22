using System.Drawing;
using UnityEngine;

public class UI_GameScene : UI_Scene
{

    enum GameObjects
    {
        StatDisplays,
        Indicators,
        MissionText,
    }

    GameObject _playerObject = null;

    public string MissionText
    {
        set { Get<GameObject>((int)GameObjects.MissionText).GetComponent<UI_MissionText>().Text = value; }
    }

    protected void Awake()
    {
        Bind<GameObject>(typeof(GameObjects));
    }

    public override void Init()
    {
        base.Init();
    }

    public void AddUpgradeIndicator(GameObject targetObject)
    {
        GameObject indicatorsGameObjet = Get<GameObject>((int)GameObjects.Indicators);
        if(indicatorsGameObjet)
        {
            UI_Indicators indicators = indicatorsGameObjet.GetComponent<UI_Indicators>();
            if(indicators)
            {
                indicators.AddUpgradeIndicator(targetObject);
            }
        }
    }

    public void RemoveUpgradeIndicator(GameObject targetObject)
    {
        GameObject indicatorsGameObjet = Get<GameObject>((int)GameObjects.Indicators);
        if (indicatorsGameObjet)
        {
            UI_Indicators indicators = indicatorsGameObjet.GetComponent<UI_Indicators>();
            if (indicators)
            {
                indicators.RemoveUpgradeIndicator(targetObject);
            }
        }
    }
}
