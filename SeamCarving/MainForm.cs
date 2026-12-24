using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ZGraphTools;

namespace SeamCarving
{
    public partial class MainForm : Form
    {
        private RGBPixel[,] originalImage;
        private RGBPixel[,] currentImage;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = ImageOperations.OpenImage(ofd.FileName);
                currentImage = (RGBPixel[,])originalImage.Clone();
                ImageOperations.DisplayImage(originalImage, picOriginal);
                ImageOperations.DisplayImage(currentImage, picProcessed);

                numTargetWidth.Maximum = ImageOperations.GetWidth(originalImage);
                numTargetHeight.Maximum = ImageOperations.GetHeight(originalImage);
                numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
                numTargetHeight.Value = ImageOperations.GetHeight(originalImage);

                lblStatus.Text = string.Format("Loaded {0}x{1}", ImageOperations.GetWidth(originalImage), ImageOperations.GetHeight(originalImage));
            }
        }

        private void btnCarveDP_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int currentH = ImageOperations.GetHeight(currentImage);

                int seamsToRemoveW = Math.Max(0, currentW - targetW);
                int seamsToRemoveH = Math.Max(0, currentH - targetH);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DP) to {0}x{1} in {2:F2} ms", targetW, targetH, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCarveDAG_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int currentH = ImageOperations.GetHeight(currentImage);

                int seamsToRemoveW = Math.Max(0, currentW - targetW);
                int seamsToRemoveH = Math.Max(0, currentH - targetH);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DAG) to {0}x{1} in {2:F2} ms", targetW, targetH, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHighlightSeam_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                RGBPixel[,] highlighted = ImageOperations.HighlightSeam(currentImage, seam, true, Color.Red);
                ImageOperations.DisplayImage(highlighted, picProcessed);
                lblStatus.Text = "Minimum Energy Vertical Seam Highlighted in Red.";
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            currentImage = (RGBPixel[,])originalImage.Clone();
            ImageOperations.DisplayImage(currentImage, picProcessed);
            numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
            numTargetHeight.Value = ImageOperations.GetHeight(originalImage);
            lblStatus.Text = "Image reset to original.";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No processed image to save.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP Image|*.bmp";
            sfd.FileName = string.Format("Output_{0}x{1}.bmp", ImageOperations.GetWidth(currentImage), ImageOperations.GetHeight(currentImage));
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ImageOperations.SaveImage(currentImage, sfd.FileName);
                lblStatus.Text = "Saved output image to: " + sfd.FileName;
            }
        }

        private void btnZGraph_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (ImageOperations.GetWidth(originalImage) <= 30)
            {
                MessageBox.Show("The image must be wider than 30 pixels.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                double[] seamCounts = { 5, 10, 15, 20, 25, 30 };
                double[] dpTimes = new double[seamCounts.Length];
                double[] dagTimes = new double[seamCounts.Length];

                // The first call is slower because C# compiles the methods, so run each one once before measuring
                TimeVerticalSeams(1, false);
                TimeVerticalSeams(1, true);

                for (int i = 0; i < seamCounts.Length; i++)
                {
                    dpTimes[i] = TimeVerticalSeams((int)seamCounts[i], false);
                    dagTimes[i] = TimeVerticalSeams((int)seamCounts[i], true);
                }

                ZGraphForm zf = new ZGraphForm("Seam Carving Execution Time: DP vs DAG", "Removed Seams (K)", "Execution Time (ms)");
                zf.add_curve("Dynamic Programming O(W*H)", seamCounts, dpTimes, Color.Blue);
                zf.add_curve("DAG Shortest Path O(V+E)", seamCounts, dagTimes, Color.Red);
                zf.Show();
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Removes k vertical seams from the original image and returns the time in ms.
        // The Remove function returns a new image, so originalImage does not change.
        private double TimeVerticalSeams(int k, bool useDag)
        {
            RGBPixel[,] image = originalImage;
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < k; i++)
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(image);
                int[] seam = useDag
                    ? SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy)
                    : SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                image = SeamCarvingAlgorithms.RemoveVerticalSeam(image, seam);
            }

            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }
    }
}
