using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            int height = energyMatrix.GetLength(0);
            int width = energyMatrix.GetLength(1);

            double[,] M = new double[height, width];    // cheapest cost to reach each pixel from column 0
            int[,] parent = new int[height, width];     // the row we came from in the previous column

            // First column: the cost is just the energy
            for (int y = 0; y < height; y++)
            {
                M[y, 0] = energyMatrix[y, 0];
            }

            // Fill the table column by column
            for (int x = 1; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int bestRow = y;
                    if (y > 0)
                        bestRow = y - 1;

                    if (M[y, x - 1] < M[bestRow, x - 1])
                        bestRow = y;

                    if (y < height - 1 && M[y + 1, x - 1] < M[bestRow, x - 1])
                        bestRow = y + 1;

                    M[y, x] = energyMatrix[y, x] + M[bestRow, x - 1];
                    parent[y, x] = bestRow;
                }
            }

            // The seam ends at the smallest value in the last column
            int minRow = 0;
            for (int y = 1; y < height; y++)
            {
                if (M[y, width - 1] < M[minRow, width - 1])
                    minRow = y;
            }

            // Go back from the last column to the first
            int[] seam = new int[width];
            seam[width - 1] = minRow;
            for (int x = width - 1; x > 0; x--)
            {
                seam[x - 1] = parent[seam[x], x];
            }

            return seam;
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            // Write your code here
            throw new NotImplementedException();
        }
    }
}
