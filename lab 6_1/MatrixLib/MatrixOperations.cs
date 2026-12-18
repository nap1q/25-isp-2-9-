namespace MatrixLib
{
    public class MatrixOperations
    {
        public static int[] GetColumnWithMinSum(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int minSum = int.MaxValue;
            int minCol = 0;

            for (int j = 0; j < cols; j++)
            {
                int sum = 0;
                for (int i = 0; i < rows; i++)
                {
                    sum += matrix[i, j];
                }

                if (sum < minSum)
                {
                    minSum = sum;
                    minCol = j;
                }
            }
            int[] result = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                result[i] = matrix[i, minCol];
            }

            return result;
        }
    }
}