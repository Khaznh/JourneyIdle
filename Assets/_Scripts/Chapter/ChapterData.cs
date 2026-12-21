using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Game/ChapterData")]
public class ChapterData : ScriptableObject
{
    public string chapterName;
    public List<Node> chapterData;

    public Sprite chapterSprite;
    public bool isComplete = false;
}

[Serializable]
public class Node
{
    public int distanceFromPreviousNode;
    public List<GameObject> enemiesInNode;
}
