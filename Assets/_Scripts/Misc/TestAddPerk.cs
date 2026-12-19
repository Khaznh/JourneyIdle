using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestAddPerk : MonoBehaviour
{
    public void Clicked()
    {
        FlowManager.Instance.ChangeScene("GameScene");
    }
}
