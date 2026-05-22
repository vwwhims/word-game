using UnityEngine;

public class WordGenerator : MonoBehaviour
{
   private static string[] wordList = {"Eye", "Bee", "Tree", "Apple", "Sun", "Moon", "Stars","Fun","Cool","Crazy","Mad","Cut","Happy","Hands","Sad","Miss","Dog","Cat","Snoop"  };
    public static string GetRandomWord ()
    {
        int randomIndex = Random.Range(0, wordList.Length); 
        string randomWord = wordList[randomIndex];

        return randomWord;
    }
}