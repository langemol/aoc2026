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
var x = mostCommonTypes[0].Key * mostCommonTypes[1].Key * mostCommonTypes[2].Key;
Console.WriteLine(x);