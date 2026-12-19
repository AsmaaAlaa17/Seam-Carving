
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
                    int leftX = WrapCoord(x - 1, width);
                    int rightX = WrapCoord(x + 1, width);
                    int topY = WrapCoord(y - 1, height);
                    int bottomY = WrapCoord(y + 1, height);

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
        private static int WrapCoord(int coordinate, int length)
        {
            return ((coordinate % length) + length) % length;
        }

        // 2. Find minimum vertical seam using Dynamic Programming
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            throw new NotImplementedException();
        }

        // 3. Find minimum vertical seam using DAG Shortest Path
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            throw new NotImplementedException();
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
