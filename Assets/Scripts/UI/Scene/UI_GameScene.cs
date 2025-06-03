using UnityEngine;

public class UI_GameScene : UI_Scene
{

    enum GameObjects
    {
        StatDisplays,
        Indicators,
    }

    public override void Init()
    {
        base.Init();

        Bind<GameObject>(typeof(GameObjects));
        Get<GameObject>((int)GameObjects.StatDisplays).GetOrAddComponent<UI_StatDisplays>();
    }
}
