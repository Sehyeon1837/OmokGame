using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _boardBackgroundText;
    
    void Start()
    {
        // CreateBackground();
    }

    void CreateBackground()
    {
        string background = "";
        for (int y = 0; y < 15; y++)
        {
            for (int x = 0; x < 15; x++)
            {
                background += "┼ ";
            }
            background += "\n";
        }
        _boardBackgroundText.text = background;
    }
    
}
