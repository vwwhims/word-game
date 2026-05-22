using UnityEngine;

public class WordInput : MonoBehaviour {

    [SerializeField] private WordManager wordManager;

    // Update is called once per frame
    void Update () {
        foreach (char letter in Input.inputString)
        {
            wordManager.TypeLetter(letter);
        }
    }
}