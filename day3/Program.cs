// assumption: input is square
bool[,] map = ReadInput();

var squares = 0;
// skip last line and column, no more room for squares.
for (int i = 0; i < map.GetLength(0)-1; i++)
{
    for (int j = 0; j < map.GetLength(1)-1; j++)
    {
        if (!map[i,j])
        {
            // no tree here
            continue;
        }

        // find squares (be careful to remain within grid horizontalle AND vertically)
        for (int squareSize = 1; squareSize < map.GetLength(1) - j && squareSize < map.GetLength(0) - i; squareSize++)
        {
            if (map[i,j+squareSize] && map[i+squareSize,j] && map[i+squareSize,j+squareSize])
            {
                squares++;
            }
        }
    }
}

Console.WriteLine($"Squares: {squares}");

// convert grid input to map where each element is true when it's a tree
static bool[,] ReadInput()
{
    var row = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(row))
    {
        throw new Exception();
    }
    var map = new bool[row.Length, row.Length];
    var i = 0;
    do
    {
        for (int j = 0; j < row.Length; j++)
        {
            map[i, j] = row[j] == '#';
        }
        row = Console.ReadLine();
        i++;
    } while (!string.IsNullOrWhiteSpace(row));
    return map;
}