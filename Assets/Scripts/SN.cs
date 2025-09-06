using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[DefaultExecutionOrder(1)]
public class GodClass : MonoBehaviour
{
    private string _myName = "NS";
    private Player[] _players;
    private void Start()
    {
        _players = FindObjectsByType<Player>(FindObjectsSortMode.None);
    }

    private void Update()
    {
        foreach (Player player in _players)
        {
            if (!player) { continue; }
            if (player.gameObject.name == _myName)
            {
                player.Damage(-100);
                continue;
            }
            player.Damage(1);
        }
    }
}
