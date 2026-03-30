using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Thêm để chuyển scene

public class CharacterSelect : MonoBehaviour
{
    private int index;
    [SerializeField] GameObject[] characters;
    [SerializeField] TextMeshProUGUI characterName;

    void Start()
    {
        index = 0;
        SelectCharacter();
    }

    public void OnPlayBtnClick()
    {
        PlayerPrefs.SetInt("SelectedCharacterIndex", index); // lưu chỉ số nhân vật
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene"); // chuyển sang scene Home
    }




    public void OnPrevBtnClick()
    {
        if (index > 0)
        {
            index--;
        }
        SelectCharacter();
    }

    public void OnNextBtnClick()
    {
        if (index < characters.Length - 1)
        {
            index++;
        }
        SelectCharacter();
    }

    private void SelectCharacter()
    {
        for (int i = 0; i < characters.Length; i++)
        {
            if (i == index)
            {
                characters[i].GetComponent<SpriteRenderer>().color = Color.white;
                characters[i].GetComponent<Animator>().enabled = true;
            }
            else
            {
                characters[i].GetComponent<SpriteRenderer>().color = Color.white;
                characters[i].GetComponent<Animator>().enabled = false;
            }
        }

        // Hiển thị tên nhân vật (nếu có)
        if (characterName != null)
        {
            characterName.text = characters[index].name;
        }
    }
}
