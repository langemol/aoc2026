string? program = null;
while (string.IsNullOrWhiteSpace(program))
{
    Console.WriteLine("Please provide robot program.");
    program = Console.ReadLine();
}

program = program.Trim();

var totalDistance = 0;
var waypoints = new []{'r','o','y','g','b','v'};
var previousInstruction = 'r';
for (int i = 0; i < program.Length; i++)
{
    var instruction = program[i];

    switch (instruction)
    {
        case 'r':
            totalDistance += 6;
        break;
        case 'o':
            if (previousInstruction != 'r')
            {
                totalDistance += 6;
            }
        break;
        case 'y':
            if (previousInstruction != 'r' && previousInstruction != 'o')
            {
                totalDistance += 6;
            }
        break;
        case 'g':
            if (previousInstruction != 'r' && previousInstruction != 'o' && previousInstruction != 'y')
            {
                totalDistance += 6;
            }
        break;
        case 'b':
            if (previousInstruction == 'b' || previousInstruction == 'v')
            {
                totalDistance += 6;
            }
        break;
        case 'v':
            if (previousInstruction == 'v')
            {
                totalDistance += 6;
            }
        break;
        default:
        throw new Exception("unknown instruction.");
    }
    previousInstruction = instruction;
}
totalDistance += Array.IndexOf(waypoints, program.Last());

Console.WriteLine($"Total distance: {totalDistance}");