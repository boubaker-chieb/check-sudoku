using System.Linq;

Func<List<List<int>>, int> checkSudoku = (List<List<int>> sudoku) =>
{
    // Verifier les lignes
    for (int i = 0; i < 9; i++)
    {
        HashSet<int> rows = new HashSet<int>();
        for (int j = 0; j < 9; j++)
        {
            if (!rows.Add(sudoku[i][j]))
            {
                return 0;
            }
        }
    }

    // Verifier les colones
    for (int j = 0; j < 9; j++)
    {
        HashSet<int> rows = new HashSet<int>();
        for (int i = 0; i < 9; i++)
        {
            if (!rows.Add(sudoku[i][j]))
            {
                return 0;
            }
        }
    }

    // Verifier les zones 3x3
    for (int rowBlock = 0; rowBlock < 3; rowBlock++)
    {
        for (int colBlock = 0; colBlock < 3; colBlock++)
        {
            HashSet<int> seen = new HashSet<int>();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (!seen.Add(sudoku[rowBlock * 3 + i][colBlock * 3 + j]))
                    {
                        return 0;
                    }
                }
            }
        }
    }
    return 1;
};

// Test valide
var sudokuSuccess = new List<List<int>>
{
    new List<int>{5,3,4,6,7,8,9,1,2},
    new List<int>{6,7,2,1,9,5,3,4,8},
    new List<int>{1,9,8,3,4,2,5,6,7},
    new List<int>{8,5,9,7,6,1,4,2,3},
    new List<int>{4,2,6,8,5,3,7,9,1},
    new List<int>{7,1,3,9,2,4,8,5,6},
    new List<int>{9,6,1,5,3,7,2,8,4},
    new List<int>{2,8,7,4,1,9,6,3,5},
    new List<int>{3,4,5,2,8,6,1,7,9}
};
var sudokuFail = new List<List<int>>
{
    new List<int>{5,3,4,6,7,8,9,1,2},
    new List<int>{6,7,2,1,9,5,3,4,8},
    new List<int>{1,9,8,3,4,2,5,6,7},
    new List<int>{8,5,9,7,6,1,4,2,3},
    new List<int>{4,2,6,8,5,3,7,9,1},
    new List<int>{7,1,3,9,2,4,8,5,6},
    new List<int>{9,6,1,5,3,7,2,8,4},
    new List<int>{2,8,7,4,1,9,6,3,5},
    new List<int>{3,4,5,2,8,6,1,7,7} // doublon ici
};
Console.WriteLine(checkSudoku(sudokuSuccess)); // 1
Console.WriteLine(checkSudoku(sudokuFail)); // 0

Func<List<List<int>>, int> checkSudokuLink = (List<List<int>> sudoku) =>
{
    // Vérifier les lignes
    bool rowsOk = sudoku
                    .All(row => row.Distinct()
                    .Count() == 9);

    // Vérifier les colones
    bool colsOk = Enumerable.Range(0, 9)
                    .All(col =>
                        sudoku.Select(row => row[col])
                            .Distinct()
                            .Count() == 9
                    );

    // Vérifier les zones 3x3
    bool block3x3Ok = Enumerable.Range(0, 3)
                        .All(blockRow =>
                        {
                            return Enumerable.Range(0, 3)
                                .All(blockCol =>
                                {
                                    return Enumerable.Range(0, 9)
                                                .Select(k => sudoku[blockRow * 3 + k / 3][blockCol * 3 + k % 3])
                                                .Distinct().Count() == 9;
                                });
                        });

    return colsOk && rowsOk && block3x3Ok ? 1 : 0;
};

Console.WriteLine(checkSudokuLink(sudokuSuccess)); // 1
Console.WriteLine(checkSudokuLink(sudokuFail)); // 0