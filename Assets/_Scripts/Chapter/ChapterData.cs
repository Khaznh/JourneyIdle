using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Game/ChapterData")]
public class ChapterData : ScriptableObject
{
    public List<Node> chapterData;
}

[Serializable]
public class Node
{
    public int distanceFromPreviousNode;
    public List<GameObject> enemiesInNode;
}
