using System.Collections.Generic; 
using UnityEngine;

public class WordManager : MonoBehaviour
{
    public List<Word> words = new List<Word>(); 

    private bool hasActiveWord;
    private Word activeWord;

    private void Start() 
    {
        AddWord(); 
        AddWord();
        AddWord();
    }

    public void AddWord()
    {
        Word word = new Word(WordGenerator.GetRandomWord());
        
        
        words.Add(word); 
        
        
        Debug.Log(word.word); 

        word.AddWord();
    }

    public void TypeLetter (char letter)
    {
        if (hasActiveWord)
        {
            if (activeWord.GetNextLetter() == letter)
            {
                activeWord.TypeLetter();
            }
        } else
        {
           foreach(Word word in words)
            {
                if (word.GetNextLetter() == letter)
                {
                    activeWord = word;
                    hasActiveWord = true;
                    word.TypeLetter();
                    break;
                }
            } 
        }

        if (hasActiveWord && activeWord.WordTyped())
        {
            has ActiveWord = false;
            words.Remove(activeWord);
            
        }
    }
}