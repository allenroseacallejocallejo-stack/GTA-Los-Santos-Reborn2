
using UnityEngine;

public class CharacterIdentity : MonoBehaviour
{
    [Header("Character Information")]
    public string characterName = "Allen Gab Thirdy";
    public string characterID = "PLAYER_B";
    public int startingMoney = 500;

    void Start()
    {
        Debug.Log("Welcome to Los Santos, " + characterName);
        Debug.Log("Character ID: " + characterID);
        Debug.Log("Starting money: $" + startingMoney);
    }
}
