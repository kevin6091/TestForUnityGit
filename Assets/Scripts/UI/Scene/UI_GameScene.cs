using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class UI_GameScene : UI_Scene
{

    enum GameObjects
    {
        StatDisplays,
    }

    public override void Init()
    {
        base.Init();

        Bind<GameObject>(typeof(GameObjects));
        Get<GameObject>((int)GameObjects.StatDisplays).GetOrAddComponent<UI_StatDisplays>();
    }
}
