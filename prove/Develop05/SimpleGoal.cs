class SimpleGoal : BaseGoal
{
    public SimpleGoal() : base()
    {
    }

    public SimpleGoal(string name, string description, int points, bool completionStatus, string goalType)
    : base(name, description, points, completionStatus, goalType)
    {
    }

}