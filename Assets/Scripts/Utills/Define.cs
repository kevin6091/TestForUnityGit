using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Define
{
    public enum State
    {
        Die,
        Eat,
        Move,
        Idle,
        Work,
        Wait,
        Angry,
        Corrupt,
        Interact,
        UsePhone,
        Emote,
        END,
    }

    public enum EventState
    {
        Enter,
        Stay,
        Exit,
    }

    #region TYPE
    public enum ItemType
    {
        Pizza,
        Apple,
        Trash,
        Money,
        Package,
        Wood,
        END,
    }

    public enum ProbType
    {
        Stand,
        Table_2,
        Table_3,
        Generator,
        AppleTree,
        FireWoods,
        GarbageCan,
        Vehicle,
        Bridge,
        END,
    }

    public enum CreatureType
    {
        Employee,
        Player,
        Customer,
        END,
    }

    public enum UpgradeType
    {
        EmployeeCountUpgrade,
        EmployeeStackingUpgrade,
        EmployeeSpeedUpgrade,
        GrossUprgade,
        PlayerSpeedUpgrade,
        PlayerStackingUpgrade,
        END,
    }
    #endregion

    public enum Sequence
    {
        END,
    }

    public enum Layer
    {
        Wall = 8,
        Floor,
        Block,
        Monster,
    }

    public enum Scene
    {
        Unknown,    //  Default
        Login,      //  Main
        Lobby,
        Game,
        END,
    }

    public enum Sound
    {
        Bgm,
        Effect,
        MaxCount,
    }

    public enum UIEvent
    {
        Click,
        Drag,
        Down,
        Up,
    }

    public enum InputEvent
    {
        KeyEvent,
        MouseEvent,
        TouchEvent,
        END,
    }

    public enum InputType
    { 
        Down,
        Press,
        Up,
        Drag,
        END,
    }

    public enum CameraMode
    {
        QuarterView_Idle,
        QuarterView_Focus,
        TopView,
        Free,
    }

    public enum WorkType
    {
        Generator,
        Serving_Stand,
        Serving_DT_Package,
        Servine_DT,
        Serving_Kiosk,
        Trash,
        TrashCan,
        Counter,
    }

    public enum Events
    {
        MoneyChanged,
        GemGain,
        CustomerUsePhone,
        CustomerUsePhoneEnter,
        MissionBegin,
        MissionComplete,
        OpeningBusiness,
        UpgradeInfra,
        BuildBridge,
        NavMeshChanged,
        BlockJoyStiack,
        UnBlockJoyStiack,
        DTVehicleSpawn,
        END,
    }
}

public interface IKeyHandler
{
    public void OnKeyboard();
}