
using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public GameObject[] characters;
    private int selectedCharacter = 0;

    void Start()
    {
        ShowSelectedCharacter();
    }

    public void NextCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        selectedCharacter =
            (selectedCharacter + 1) % characters.Length;

        ShowSelectedCharacter();
    }

    public void PreviousCharacter()
    {
        if (characters == null || characters.Length == 0)
            return;

        selectedCharacter =
            (selectedCharacter - 1 + characters.Length)
            % characters.Length;

        ShowSelectedCharacter();
    }

    void ShowSelectedCharacter()
    {
        if (characters == null)
            return;

        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i] != null)
                characters[i].SetActive(i == selectedCharacter);
        }
    }
}
