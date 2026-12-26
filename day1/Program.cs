var typeIds = new List<int>();

while(true)
{
    var typeId = Console.ReadLine();
    if(string.IsNullOrEmpty(typeId))
    {
        break;
    }

    typeIds.Add(int.Parse(typeId));
}


var mostCommonTypes = typeIds.CountBy(i => i).OrderByDescending(k => k.Value).ToList();
// Part 1
var x = mostCommonTypes[0].Key * mostCommonTypes[1].Key * mostCommonTypes[2].Key;
Console.WriteLine($"Part 1: {x}");
// Part 2
var y = mostCommonTypes[mostCommonTypes.Count-1].Key * mostCommonTypes[mostCommonTypes.Count-2].Key * mostCommonTypes[mostCommonTypes.Count-3].Key;
Console.WriteLine($"Part 2: {y}");