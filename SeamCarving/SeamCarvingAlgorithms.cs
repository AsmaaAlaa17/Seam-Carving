using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    public class SeamCarvingAlgorithms
    {
        // 1. Calculate Dual-Gradient Energy
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            double[,] energyMatrix = new double[height, width];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int leftX = WrapIndex(x - 1, width);
                    int rightX = WrapIndex(x + 1, width);
                    int topY = WrapIndex(y - 1, height);
                    int bottomY = WrapIndex(y + 1, height);

                    RGBPixel left = imageMatrix[y, leftX];
                    RGBPixel right = imageMatrix[y, rightX];
                    RGBPixel top = imageMatrix[topY, x];
                    RGBPixel bottom = imageMatrix[bottomY, x];

                    double dxR = (double)right.red - left.red;
                    double dxG = (double)right.green - left.green;
                    double dxB = (double)right.blue - left.blue;

                    double dyR = (double)bottom.red - top.red;
                    double dyG = (double)bottom.green - top.green;
                    double dyB = (double)bottom.blue - top.blue;

                    double dx2 = dxR * dxR + dxG * dxG + dxB * dxB;
                    double dy2 = dyR * dyR + dyG * dyG + dyB * dyB;

                    energyMatrix[y, x] = Math.Sqrt(dx2 + dy2);
                }
            }

            return energyMatrix;
        }

        // Wrap coordinates around image boundaries
        private static int WrapIndex(int coordinate, int length)
        {
            return ((coordinate % length) + length) % length;
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);

            double[,] M = new double[H, W];    // M[y, x] = cheapest path from row 0 to (y, x)
            int[,] parent = new int[H, W];     // column chosen in row y - 1

            // Base case: row 0
            for (int x = 0; x < W; x++)
            {
                M[0, x] = energyMatrix[0, x];
                parent[0, x] = -1;             // no parent
            }

            // Fill the table row by row
            for (int y = 1; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    double best = double.PositiveInfinity;
                    int bestX = x;

                    // Check left, middle, right; strict < keeps the leftmost on a tie
                    if (x > 0 && M[y - 1, x - 1] < best)
                    {
                        best = M[y - 1, x - 1];
                        bestX = x - 1;
                    }
                    if (M[y - 1, x] < best)
                    {
                        best = M[y - 1, x];
                        bestX = x;
                    }
                    if (x < W - 1 && M[y - 1, x + 1] < best)
                    {
                        best = M[y - 1, x + 1];
                        bestX = x + 1;
                    }

                    M[y, x] = energyMatrix[y, x] + best;
                    parent[y, x] = bestX;
                }
            }

            // The seam ends at the smallest value of the last row
            int minX = 0;
            for (int x = 1; x < W; x++)
            {
                if (M[H - 1, x] < M[H - 1, minX])
                    minX = x;
            }

            // Backtrack from the bottom row to the top row
            int[] seam = new int[H];
            seam[H - 1] = minX;
            for (int y = H - 2; y >= 0; y--)
            {
                seam[y] = parent[y + 1, seam[y + 1]];
            }

            return seam;
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            int H = energyMatrix.GetLength(0);
            int W = energyMatrix.GetLength(1);

            double[,] distTo = new double[H, W];   // shortest distance from the top row
            int[,] edgeTo = new int[H, W];         // column of the previous vertex

            // Initialise: row 0 are the sources, everything else is unreached
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    distTo[y, x] = (y == 0) ? energyMatrix[0, x] : double.PositiveInfinity;
                    edgeTo[y, x] = -1;
                }
            }

            // Row by row is a topological order, so each edge is relaxed once
            for (int y = 0; y < H - 1; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    // Edges go to (y+1, x-1), (y+1, x), (y+1, x+1)
                    for (int nextX = x - 1; nextX <= x + 1; nextX++)
                    {
                        if (nextX < 0 || nextX >= W)
                            continue;              // no edge outside the image

                        double candidate = distTo[y, x] + energyMatrix[y + 1, nextX];
                        if (candidate < distTo[y + 1, nextX])
                        {
                            distTo[y + 1, nextX] = candidate;
                            edgeTo[y + 1, nextX] = x;
                        }
                    }
                }
            }

            // The shortest path ends at the closest vertex of the last row
            int minX = 0;
            for (int x = 1; x < W; x++)
            {
                if (distTo[H - 1, x] < distTo[H - 1, minX])
                    minX = x;
            }

            // Follow edgeTo back to the top row
            int[] seam = new int[H];
            seam[H - 1] = minX;
            for (int y = H - 2; y >= 0; y--)
            {
                seam[y] = edgeTo[y + 1, seam[y + 1]];
            }

            return seam;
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

        // 5. Remove vertical seam
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            RGBPixel[,] newImage = new RGBPixel[height, width - 1];

            for (int y = 0; y < height; y++)
            {
                int newX = 0;

                for (int x = 0; x < width; x++)
                {
                    if (x == seam[y])
                        continue;

                    newImage[y, newX] = imageMatrix[y, x];
                    newX++;
                }
            }

            return newImage;
        }

        // 6. Remove horizontal seam
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            RGBPixel[,] newImage = new RGBPixel[height - 1, width];

            for (int x = 0; x < width; x++)
            {
                int newY = 0;

                for (int y = 0; y < height; y++)
                {
                    if (y == seam[x])
                        continue;

                    newImage[newY, x] = imageMatrix[y, x];
                    newY++;
                }
            }

            return newImage;
        }
    }
}
