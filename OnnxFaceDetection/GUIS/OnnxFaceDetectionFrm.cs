using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OnnxFaceDetection.ML.DataModels;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace OnnxFaceDetection.GUIS
{
    public partial class OnnxFaceDetectionFrm : Form
    {

        [AllowNull]
        private OpenFileDialog _odl;
        [AllowNull]
        private InferenceSession _session;
        [AllowNull]
        private Bitmap loadedImage;
        public const int featuresPerBox = 5;
        public OnnxFaceDetectionFrm()
        {
            InitializeComponent();
            var _Prodir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../", "ML"));
            var _yolov8x = Path.Combine(_Prodir, "OnnxModels", "yolov8x-face-lindevs.onnx");
            _odl = new OpenFileDialog { Filter = "Image Files|*.jpg;*.png;*.bmp" };
            _session = new InferenceSession(_yolov8x);
        }

        private void btnbrow_Click(object sender, EventArgs e)
        {
            try
            {
                if (_odl.ShowDialog() == DialogResult.OK)
                {
                    loadedImage = new Bitmap(_odl.FileName);
                    PB.Image = loadedImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
        private void btndet_Click(object sender, EventArgs e)
        {
            try
            {
                if (loadedImage == null)
                {
                    MessageBox.Show("Please load an image first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                PB.Image = DetectFaces(loadedImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private Bitmap DetectFaces(Bitmap image)
        {
            var inputTensor = PreprocessImage(image);
            var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor("images", inputTensor) };

            using var results = _session.Run(inputs);
            var output = results.First().AsTensor<float>().ToArray();

            return DrawBoundingBoxes(image, ApplyNonMaxSuppression(output, 0.5f, 0.4f));
        }

        private DenseTensor<float> PreprocessImage(Bitmap image)
        {
            var resized = new Bitmap(image, new Size(ImageSettings.ImageWidth, ImageSettings.ImageHeight));
            var tensorData = new float[1 * 3 * ImageSettings.ImageHeight * ImageSettings.ImageWidth];
            int index = 0;
            for (int y = 0; y < ImageSettings.ImageHeight; y++)
            {
                for (int x = 0; x < ImageSettings.ImageWidth; x++)
                {
                    var pixel = resized.GetPixel(x, y);
                    tensorData[index++] = pixel.R / 255f;
                    tensorData[index++] = pixel.G / 255f;
                    tensorData[index++] = pixel.B / 255f;
                }
            }
            return new DenseTensor<float>(tensorData, new[] { 1, 3, ImageSettings.ImageHeight, ImageSettings.ImageWidth });
        }

        private List<BoundingBox2> ApplyNonMaxSuppression(float[] output, float confidenceThreshold, float iouThreshold)
        {
            List<BoundingBox2> boxes = new List<BoundingBox2>();
            int numDetections = output.Length / featuresPerBox;

            for (int i = 0; i < numDetections; i++)
            {
                int index = i * featuresPerBox;
                float confidence = Sigmoid(output[index + 4]);
                if (confidence > confidenceThreshold)
                {
                    float xCenter = Sigmoid(output[index]);
                    float yCenter = Sigmoid(output[index + 1]);
                    float width = output[index + 2];
                    float height = output[index + 3];

                    float x = xCenter - (width / 2);
                    float y = yCenter - (height / 2);

                    boxes.Add(new BoundingBox2
                    {
                        Dimensions = new BoundingBoxDimensions2 { X = x, Y = y, Width = width, Height = height },
                        Confidence = confidence
                    });
                }
            }
            return boxes;
        }

        private float Sigmoid(float x)
        {
            return 1 / (1 + (float)Math.Exp(-x));
        }

        private Bitmap DrawBoundingBoxes(Bitmap image, List<BoundingBox2> boxes)
        {
            Bitmap outputImage = new Bitmap(image);
            using var g = Graphics.FromImage(outputImage);
            int imgWidth = image.Width;
            int imgHeight = image.Height;

            foreach (var box in boxes)
            {
                int x = (int)(box.Dimensions.X * imgWidth / ImageSettings.ImageWidth);
                int y = (int)(box.Dimensions.Y * imgHeight / ImageSettings.ImageHeight);
                int w = (int)(box.Dimensions.Width * imgWidth / ImageSettings.ImageWidth);
                int h = (int)(box.Dimensions.Height * imgHeight / ImageSettings.ImageHeight);

                using Pen pen = new Pen(box.BoxColor, 3);
                g.DrawRectangle(pen, x, y, w, h);
            }
            return outputImage;
        }





    }
}
