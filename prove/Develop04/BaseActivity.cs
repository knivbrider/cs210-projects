class BaseActivity
{
    private string _name;
    private string _description;
    private int _duration;
    private DateTime _endTime;

    public BaseActivity()
    {
        //for debug purposes
        _duration = 30; //replace with call to ObtainDuration()
    }

    public void StartActivity()
    {
        //To complete still
    }

    public void StartTimer()
    {
        _endTime = DateTime.Now.AddSeconds(_duration);
    }

    public bool HasTimerExpired()
    {
        return DateTime.Now > _endTime;
    }

    public void RunCountDownMessage(string message, int seconds)
    {
        Console.CursorVisible = false;
        for(int i=seconds; i>= 1; i--) //count down from [seconds] to 0
        {
            Console.Clear();                        //clear the console for new "frame"
            Console.Write($"{message} - {i}");      //Display new "frame"
            Thread.Sleep(1000);                     //Wait for 1 second
        }
        Console.CursorVisible = true;
    }

    public void DisplaySpinner(string message, int seconds)
    {
        List<string> spinnerFrames = new List<string> {"  ====  \n / |||\nO  OOO", 
        "  ====\n  ||||\n  OOO O", "  ====  \n  ||| \\ \n  OOO  O", "  ====\n  ||||\n O OOO"};
        int index = 0;
        Console.CursorVisible = false;
        for(int i=seconds*4; i>= 1; i--) //count down from [seconds] to 0
        {
            Console.Clear(); //clear the console for new "frame"
            Console.Write($"{message}\n\n{spinnerFrames[index++ % spinnerFrames.Count]}"); //Display new "frame"
            Thread.Sleep(250); //Wait for a 1/4 second (1 sec per animation loop)
        }
        Console.CursorVisible = true;
    }


}