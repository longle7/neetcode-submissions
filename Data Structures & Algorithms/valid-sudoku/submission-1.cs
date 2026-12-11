public class Solution {
    public bool IsValidSudoku(char[][] board) {
        return CheckRows(board) && CheckCols(board) && CheckBoxes(board);
    }

    public static bool CheckRows(char[][] board)
    {
        for (int i = 0; i < board.Length; i++)
        {
            var myMap = new HashSet<char>();
            for (int j = 0; j < board.Length; j++)
            {
                if (board[i][j] == '.') continue;
                if (!myMap.Add(board[i][j])) return false;
            }
        }
        return true;
    }

    public static bool CheckCols(char[][] board)
    {
        for (int i = 0; i < board.Length; i++)
        {
            var myMap = new HashSet<char>();
            for (int j = 0; j < board.Length; j++)
            {
                if (board[j][i] == '.') continue;
                if (!myMap.Add(board[j][i])) return false;
            }
        }
        return true;
    }

    public static bool CheckBoxes(char[][] board)
    {
        for (int i = 0; i <= 8; i++)
        {
            int startRow = i / 3 * 3;
            int startCol = i % 3 * 3;
            var myMap = new HashSet<char>();

            for (int row = startRow; row < startRow + 3; row++)
            {
                for (int col = startCol; col < startCol + 3; col++)
                {
                    char cur = board[row][col];
                    if (cur == '.') continue;

                    if (!myMap.Add(cur)) return false;
                }
            }
        }
        return true;
    }
}
