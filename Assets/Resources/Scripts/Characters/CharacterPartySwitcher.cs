using UnityEngine;

public class CharacterPartySwitcher : MonoBehaviour
{
    [Header("Characters")]
    public SpineTopDownCharacter[] characters;

    [Header("Settings")]
    public int startingCharacter = 0;

    private int currentIndex = -1;

    void Start()
    {
        if (characters == null || characters.Length == 0)
            return;

        startingCharacter = Mathf.Clamp(
            startingCharacter, 0, characters.Length - 1
        );

        Vector3 startPosition =
            characters[startingCharacter].transform.position;

        foreach (var character in characters)
        {
            if (character != null)
                character.gameObject.SetActive(false);
        }

        SwitchCharacter(startingCharacter, startPosition);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwitchCharacter(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SwitchCharacter(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            SwitchCharacter(2);
    }

    public void SwitchCharacter(int index)
    {
        if (characters == null ||
            index < 0 || index >= characters.Length ||
            characters[index] == null ||
            index == currentIndex)
            return;

        Vector3 position = currentIndex >= 0
            ? characters[currentIndex].transform.position
            : characters[index].transform.position;

        SwitchCharacter(index, position);
    }

    void SwitchCharacter(int index, Vector3 position)
    {
        if (currentIndex >= 0)
        {
            characters[currentIndex].gameObject.SetActive(false);
        }

        currentIndex = index;

        SpineTopDownCharacter next = characters[currentIndex];

        next.transform.position = position;
        next.gameObject.SetActive(true);

        next.ResetCharacter();

        Debug.Log("Current Character: " + next.name);
    }
}