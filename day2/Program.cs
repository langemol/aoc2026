string? program = null;
while (string.IsNullOrWhiteSpace(program))
{
    Console.WriteLine("Please provide robot program.");
    program = Console.ReadLine();
}

program = program.Trim();

var totalDistance = 0;

var previousInstruction = Waypoint.Red;
for (int i = 0; i < program.Length; i++)
{
    var instruction = program[i];

    switch (instruction)
    {
        case Waypoint.Red:
            totalDistance += Waypoint.ColorCount;
        break;
        case Waypoint.Orange:
            if (previousInstruction != Waypoint.Red)
            {
                totalDistance += Waypoint.ColorCount;
            }
        break;
        case Waypoint.Yellow:
            if (previousInstruction != Waypoint.Red && previousInstruction != Waypoint.Orange)
            {
                totalDistance += Waypoint.ColorCount;
            }
        break;
        case Waypoint.Green:
            if (previousInstruction != Waypoint.Red && previousInstruction != Waypoint.Orange && previousInstruction != Waypoint.Yellow)
            {
                totalDistance += Waypoint.ColorCount;
            }
        break;
        case Waypoint.Blue:
            if (previousInstruction == Waypoint.Blue || previousInstruction == Waypoint.Violet)
            {
                totalDistance += Waypoint.ColorCount;
            }
        break;
        case Waypoint.Violet:
            if (previousInstruction == Waypoint.Violet)
            {
                totalDistance += Waypoint.ColorCount;
            }
        break;
        default:
        throw new Exception("unknown instruction.");
    }
    previousInstruction = instruction;
}
totalDistance += Array.IndexOf(Waypoint.Waypoints, program.Last());

Console.WriteLine($"Total distance: {totalDistance}");

class Waypoint
{
    public const char Red = 'r';

    public const char Orange ='o';
    public const char Yellow = 'y';
    public const char Green = 'g';
    public const char Blue = 'b';
    public const char Violet = 'v';

    public static readonly char[] Waypoints = [Red, Orange, Yellow, Green, Blue, Violet];
    public static int ColorCount
    {
        get => Waypoints.Length;
    }
}