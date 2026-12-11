OnnxFaceDetection

A C# Windows Forms application for image-based face detection using ONNX Runtime and a YOLOv8-based face detection model.

Application Preview
![Face Detection](images/Face-dry.PNG)
Illustrative interface showing face-detection bounding boxes and confidence scores. This is a visual concept, not an actual application benchmark.

Project Overview

OnnxFaceDetection is a Windows desktop application that processes selected images using a pre-trained ONNX face detection model.

Main Features

* Select JPG, JPEG, PNG and BMP images.
* Process images using ONNX Runtime.
* Detect potential human faces.
* Generate bounding boxes.
* Display detection results visually.

Technologies

Technology	Purpose
C#	Programming language
.NET 9 Windows	Framework
Windows Forms	Desktop UI
ONNX Runtime 1.21.0	AI inference
YOLOv8 Face Model	Face detection
System.Drawing	Image visualization

Detection Workflow

flowchart TD
    A[Select Image] --> B[Load Bitmap]
    B --> C[Resize to 640x640]
    C --> D[Image Preprocessing]
    D --> E[Create Input Tensor]
    E --> F[ONNX Runtime]
    F --> G[Face Detection Model]
    G --> H[Process Predictions]
    H --> I[Bounding Boxes]
    I --> J[Display Detection Image]

Project Structure

OnnxFaceDetection/
├── OnnxFaceDetection.sln
└── OnnxFaceDetection/
    ├── OnnxFaceDetection.csproj
    ├── Program.cs
    ├── GUIS/
    │   ├── OnnxFaceDetectionFrm.cs
    │   ├── OnnxFaceDetectionFrm.Designer.cs
    │   └── OnnxFaceDetectionFrm.resx
    └── ML/
        └── DataModels/
            ├── BoundingBox.cs
            ├── BoundingBoxFace.cs
            ├── FaceInput.cs
            ├── FacePredictions.cs
            ├── ImageSettings.cs
            └── ObjectDetectionMl.cs

Image Processing

1. Image Input

The user selects an image through the Windows Forms interface.

2. Preprocessing

The image is resized to 640 × 640 pixels and RGB values are normalized by dividing by 255.

Expected tensor shape:

[1, 3, 640, 640]

The actual tensor layout and color order must be verified against the ONNX model.

3. ONNX Inference

The application uses Microsoft.ML.OnnxRuntime to execute the model.

Expected model filename:

yolov8x-face-lindevs.onnx

Expected input name in the current implementation:

images

4. Detection Results

The current implementation interprets candidate predictions as:

* X coordinate
* Y coordinate
* Width
* Height
* Confidence

It applies a confidence threshold of 0.5.

5. Bounding Box Visualization

The application draws rectangles around candidate face locations and displays the resulting image.

Main Classes

Class	Responsibility
Program.cs	Application startup
OnnxFaceDetectionFrm.cs	Main UI and inference workflow
ImageSettings.cs	Image dimensions
BoundingBox.cs	Detection rectangle data
BoundingBoxFace.cs	Face bounding-box data
FaceInput.cs	Input image
FacePredictions.cs	Prediction data
ObjectDetectionMl.cs	Additional output parser

Installation

Requirements:

* Windows OS
* Visual Studio
* .NET 9 SDK
* Windows Forms support
* Microsoft.ML.OnnxRuntime 1.21.0
* Compatible ONNX model file

Model Location

The code expects the model at a runtime path resolved relative to the application directory:

ML/OnnxModels/yolov8x-face-lindevs.onnx

The model is not included in the supplied repository archive.

Run the Project

1. Clone the repository.
2. Open OnnxFaceDetection.sln.
3. Restore NuGet packages.
4. Add the compatible ONNX model.
5. Build the solution.
6. Run the application.
7. Select an image and click Detect.

Current Capabilities

Feature	Status
Windows Forms UI	Implemented
Image selection	Implemented
ONNX integration	Implemented
Image preprocessing	Implemented; requires validation
Detection candidate processing	Implemented
Bounding box visualization	Implemented
True IoU-based NMS	Not implemented
Webcam detection	Not implemented
Video processing	Not implemented
Face recognition	Not implemented
Face tracking	Not implemented
Face landmarks	Not demonstrated
Liveness detection	Not implemented

Technical Limitations

1. Tensor memory layout needs verification.
2. Direct square resizing may distort images.
3. The current NMS method does not perform actual IoU-based suppression.
4. The output decoder assumes five values per candidate.
5. Bitmap and ONNX session resources need proper disposal.
6. Inference currently runs in the UI event flow and can block the interface.
7. Model input/output metadata has not been verified because the model file is absent.

Testing Checklist

* [ ]	Verify ONNX model input and output.
* [ ]	Verify RGB/BGR color order.
* [ ]	Verify NCHW/NHWC tensor layout.
* [ ]	Validate bounding-box coordinates.
* [ ]	Test images with one face.
* [ ]	Test images with multiple faces.
* [ ]	Test images without faces.
* [ ]	Test different image sizes.
* [ ]	Measure inference time and memory usage.

Conclusion

OnnxFaceDetection demonstrates image-based face detection using C#, Windows Forms, ONNX Runtime and a YOLOv8-based face detection model.

It provides an example of integrating machine learning inference into a .NET desktop application through image preprocessing, model execution, prediction processing and bounding-box visualization.

Project Type: Computer Vision / Face Detection
Language: C#
Framework: .NET 9 Windows Forms
Inference Engine: ONNX Runtime
Model: YOLOv8-based Face Detection

⸻
![Face Detection](images/Face-dry.PNG)


Documentation is based on the supplied source code. Model-specific behavior remains unverified until the actual ONNX model is inspected.
