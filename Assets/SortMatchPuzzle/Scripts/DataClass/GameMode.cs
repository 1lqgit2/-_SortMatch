using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public enum GameMode
    {
        Playing, Pause, Win, Shuffle, Recolor, Undo, AddBox, BlockAnimating
    }
    public enum TutorialID
    {
        None = 0,
        FirstLevel = 1,
        SecondLevel = 2,
        Shuffle = 3, 
        Recolor = 4, 
        Undo = 5, 
        AddBox = 6,
        InvisibleBlock = 7,
        LockBlock = 8
    }
    [System.Serializable]
    public class ShopData
    {
        public Pack[] packs;
        public Ads[] ads;
        public Coin[] coins;
    }
    [System.Serializable]
    public class SuccessError
    {
        public ToasterState type;
        public string title;
        public Sprite sprite;
        public string message;

    }
    public enum ToasterState
    {
        PaymentFailed, PaymentSuccess, InternetError, LockFeature, NetworkError
    }
    public enum LevelFailedType
    {
        NoMoves, NoColorMatch
    }
    [System.Serializable]
    public class ContinuePopupData
    {
        public LevelFailedType type;
        public string title;
        public string description;
        public Sprite icon;
        public int coins;
        public int rewardCount;

    }
    public class RecentlyAddedScreen
    {
        public string name;
        public GameObject gameObject;
        public UIPage page;

    }
    [System.Serializable]
    public static class ScreenState
    {
        public static string LevelPanel = "LevelPanel";
        public static string LevelCompletePanel = "LevelCompletePanel";
        public static string HomePanel = "HomePanel";
        public static string CollectionPanel = "CollectionPanel";
        public static string ShopPanel = "ShopPanel";
        public static string LevelFailedPopup = "LevelFailedPopup";
        public static string NoMoreLivesPopup = "NoMoreLivesPopup";
    }

    [System.Serializable]
    public class Pack
    {
        public string id;
        public string title;
        public int coin;
        public int shuffle;
        public int recolor;
        public int undo;
        public int addbox;
        public int livestime;
        public string amount;
    }
    [System.Serializable]
    public class Ads
    {
        public string id;
        public bool ispurchsed;
        public string amount;

    }
    [System.Serializable]
    public class Coin
    {
        public string id;
        public int coin;
        public string amount;
    }

    [System.Serializable]
    public class MatchParticle
    {
        public Color color1;
        public Color color2;
        public int startFrame;
    }
    [System.Serializable]
    public enum BoosterType
    {
       Shuffle = 0, Recolor = 1, Undo = 2, AddBox = 3
    }

    [System.Serializable]
    public class BoosterData
    {
        public BoosterType type;
        public string title;
        public Sprite icon;
        public Sprite inActiveIcon;
        public string description;
        public int coins;
        public int noOfBuy;
        public int noOfClaim;
        public int unlockLevel;
        public string tutorialMessage;
    }

    [System.Serializable]
    public class BoosterPopup
    {
        public BoosterType type;
        public string title;
        public Sprite icon;
        public string description;
        public int coins;
        public int noOfBuy;
        public int noOfClaim;
        public int unlockLevel;
    }

    [System.Serializable]
    public class AllItems
    {
        public int levelIndex = 0;
        public LevelMeta levelMeta;
        public SlotsWrapper slots; 
        public List<Move> undoMoves;
    }

    [System.Serializable]
    public class SlotsWrapper
    {
        public List<Slot> slots; // This matches the JSON structure
    }

    [System.Serializable]
    public class LevelMeta
    {
        public int difficulty;
        public LevelConditions levelConditions;
        public List<object> obstacleObjectives; // If you know the type, replace object with the specific type
    }

    [System.Serializable]
    public class LevelConditions
    {
        public int totalTime = -1;
        public int totalMoves;
        public List<TotalObjective> totalObjectives;
    }

    [System.Serializable]
    public class TotalObjective
    {
        public int objective;
        public int count;
    }

    [System.Serializable]
    public class Slot
    {
        public int type;
        public int index;
        public int size;
        public List<GameItem> gameItems;
        public List<TotalObjective> slotObjectives; // Replace object with specific type if available
        public Position position;
        public Rotation rotation;
    }

    [System.Serializable]
    public class GameItem
    {
        public List<int> items; // List of integers representing items
    }

    [System.Serializable]
    public class Position
    {
        public float x;
        public float y;
        public float z;
    }

    [System.Serializable]
    public class Rotation
    {
        public float x;
        public float y;
        public float z;
    }
}