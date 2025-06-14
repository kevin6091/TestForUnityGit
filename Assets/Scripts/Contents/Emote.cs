using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Emote : MonoBehaviour
{
    public enum EmoteType
    {
        Nice,
        END
    }

    public Emote.EmoteType Type { get; set; } = Emote.EmoteType.END;
}
