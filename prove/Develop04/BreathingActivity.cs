class BreathingActivity : BaseActivity
{

    public BreathingActivity(): base()
    {
        //calls BaseActivity parent-class constructer.
    }

    public void RunActivity()
    {
        RunCountDownMessage("Get Ready to BREATH!", 3);
        StartTimer();
        while (!HasTimerExpired())
        {
            RunCountDownMessage("Breath in", 4);
            RunCountDownMessage("Breath out", 6);
        }
    }


}