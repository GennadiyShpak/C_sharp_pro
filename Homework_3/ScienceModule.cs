namespace homework3;

public class  ScienceModule : StationModule
{
    public List<string> ResearchProjects = new List<string>();

    public override void Start()
    {
        base.Start();
        Console.WriteLine("The microscopes are now preparing for research.");
    }
}