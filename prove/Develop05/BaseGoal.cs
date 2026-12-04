abstract class BaseGoal
{
    private string _name;
    private string _description;
    private int _points;
    
    private bool _completionStatus;

    private string _goalType; //not sure if this is necesary 

    public BaseGoal(string name, string description, int points, bool completionStatus, string goalType)
    {
        _name = name;
        _description = description;
        _points = points;
        _completionStatus = completionStatus;
        _goalType = goalType;
    }

    public BaseGoal()   //called when making a new goal
    {
        setName();
        setDescription();
        setPoints();
        _completionStatus = false;
        //_goalType = goalType; //add goalType as an arg above
    }

    private void setName()
    {
        Console.Write("Input goal name: ");
        _name = Console.ReadLine();
    }

        private void setDescription()
    {
        Console.Write("Input goal description: ");
        _description = Console.ReadLine();
    }

    private void setPoints()
    {
        Console.Write("Input how many points goal completion is worth: ");
        _points = int.Parse(Console.ReadLine());
    }

    public virtual string GetConsoleString()
    {
        string status = " ";
        if (_completionStatus)
        {
            status = "X";
        }
        return $"[{status}] Name: {_name} - Description: {_description} - Points: {_points} ";
    }

    public int MarkComplete()
    {
        _completionStatus = true;
        return _points;
    }

    public abstract int RecordEvent();

}