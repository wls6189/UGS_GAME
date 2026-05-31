using System;
using TMPro;
using UnityEngine;

public class DeckCharacter : MonoBehaviour
{

    [SerializeField]
    TextMeshProUGUI characterNameTmp;
    public Action<string> onDelete;
    string charcterName;

    public void SetCharacterName(string name)
    {
        charcterName = name;
        characterNameTmp.text = charcterName;
    }

    public void DeleteThis()
    {
        if(onDelete !=null)
        {
            onDelete(charcterName);
            Destroy(gameObject);
        }
    }
}
