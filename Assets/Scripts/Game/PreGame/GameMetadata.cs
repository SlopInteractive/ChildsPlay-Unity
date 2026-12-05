using System;
using System.Collections.Generic;

public struct GameMetadata
{
    public const string RoundCountKey = "roundCount";

    public string LobbyName { get; set; }
    public GameMode Mode { get; set; }
    // public bool[] ItemBools { get; set; }
    // public bool[] MapBools { get; set; }
    public int RoundCount { get; set; }
    
    public enum GameMode
    {
        Normal = 0,
        Abnormal = 1
    };
    
    public static GameMode ModeFromString(string value)
    {
        return value switch
        {
            "normal" => GameMode.Normal,
            "abnormal" => GameMode.Abnormal,
            _ => throw new ArgumentOutOfRangeException(nameof(value), $"Invalid GameMode value: {value}")
        };
    }
    
    public GameMetadata(Dictionary<string, string> meta)
    {
        LobbyName = "xd";
        Mode = (GameMode)int.Parse(meta["mode"]);
        // ItemBools = new bool[meta["itemBools"].Length];
        // for (var i = 0; i < meta["itemBools"].Length; i++)
        // {
        //     ItemBools[i] = meta["itemBools"][i] == '1';
        // }
        // MapBools = new bool[meta["mapBools"].Length];
        // for (var i = 0; i < meta["mapBools"].Length; i++)
        // {
        //     MapBools[i] = meta["mapBools"][i] == '1';
        // }
        RoundCount = int.Parse(meta[RoundCountKey]);
    }
    
    public Dictionary<string, string> ToDictionary()
    {
        var meta = new Dictionary<string, string>
        {
            // { "lobbyName", LobbyName },
            { "mode", ((int)Mode).ToString() },
            // { "itemBools", string.Join("", Array.ConvertAll(ItemBools, b => b ? "1" : "0")) },
            // { "mapBools", string.Join("", Array.ConvertAll(MapBools, b => b ? "1" : "0")) },
            { RoundCountKey, RoundCount.ToString() }
        };
        return meta;
    }
}