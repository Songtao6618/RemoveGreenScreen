using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace RemoveGreenScreen
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : System.Windows.Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Grid_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (string file in files)
                {
                    string extension = Path.GetExtension(file);
                    if(extension != ".png" && extension != ".jpg" && extension != ".jfif")
                    {
                        MessageBox.Show($"不支持的文件格式：{extension}");
                        return;
                    }
                }
                foreach (string file in files)
                {
                    var image = new Mat(file);
                    Scalar lowerBound = new Scalar(0, 100, 0); // 绿色的下界
                    Scalar upperBound = new Scalar(100, 255, 100); // 绿色的上界

                    Mat mask = new Mat();
                    Cv2.InRange(image, lowerBound, upperBound, mask);

                    Cv2.BitwiseNot(mask, mask);
                    // 读取背景图像（如果需要替换为静态背景）
                    //Mat background = new Mat("path_to_background_image.jpg");
                    Mat background = new Mat(image.Size(), image.Type(),Scalar.All(0)); // 如果背景是纯色，可以这样初始化

                    Mat srcWithAlpha = new Mat();
                    Cv2.CvtColor(image, srcWithAlpha, ColorConversionCodes.BGR2BGRA);


                    // 应用掩模到背景图像（可选）
                    Mat result = new Mat();
                    srcWithAlpha.CopyTo(result, mask); // 复制原图到结果图，但只复制非绿幕区域
                                                       //background.CopyTo(result, mask); // 在非绿幕区域上覆盖背景（如果有需要）

                    // 显示结果或保存结果
                    //Cv2.ImShow("Result", result);
                    //Cv2.WaitKey(0); // 等待按键后关闭窗口
                    //Cv2.DestroyAllWindows();
                    string dir = Path.Combine(Environment.CurrentDirectory, "output");
                    string outputName = Path.Combine(dir, Path.GetFileName(file).Replace(Path.GetExtension(file), ".png"));

                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);
                    if (File.Exists(outputName))
                        File.Delete(outputName);

                    Cv2.ImWrite(outputName, result);
                }
                MessageBox.Show("图片已保存到软件根目录");
            }
        }

        private void Grid_PreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Link; // 或者 DragDropEffects.Move，取决于你的需求
            }
        }
    }
}
