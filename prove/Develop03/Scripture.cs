class Scripture
{
    private List<Word> _words;
    //ToDo -> add scripture ref.

    public Scripture (string bookName, int chapter, int verse, string text)
    {
        _words = ConvertToWordList(text);
    }
    public Scripture (string bookName, int chapter, int stastVerse, int endVerse, string text)
    {
        _words = ConvertToWordList(text);
    }


    private List<Word> ConvertToWordList(string text)
    {
        List<Word> tempWordList = new List<Word>();

        string[] tempWords = text.Split(' ');
        foreach(string w in tempWords)
        {
            //Console.WriteLine(w);
            Word tempWord = new Word(w);
            tempWordList.Add(tempWord);
        }
        
        return tempWordList;
    }

    public void ShowScripture()
    {
        foreach(Word word in _words)
        {
            word.Display();
        }
        
    }
}