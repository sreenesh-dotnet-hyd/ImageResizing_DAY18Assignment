using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using System.IO;
using System.Diagnostics;

namespace ImageResizing_DAY18Assignment
{
    internal class Program
    {
        public static void ResizeImages(string imagePath, string outputImgName)
        {
            Console.WriteLine("Processing:" + imagePath);
            int width = 150;
            int height = 150;

            string outputDir = @"C:\Users\Sreenesh.Reddy\source\practice_repos\ImageResizing_DAY18Assignment\ImageResizing_DAY18Assignment\Thumbnails\";
            using (Image image = Image.Load(imagePath)) 
            {
                image.Mutate(x => x.Resize(width, height));
                string outputPath = Path.Combine(outputDir, outputImgName);
                image.Save(outputPath, new JpegEncoder { Quality = 90 });
                Console.WriteLine("Completed:" + imagePath + " -> " + outputPath);

            }
        }

        static void Main(string[] args)
        {
            string folderPath = @"C:\Users\Sreenesh.Reddy\source\practice_repos\ImageResizing_DAY18Assignment\ImageResizing_DAY18Assignment\Images\";

            List<int> images = new List<int> { 1, 2, 3, 4, 5 };
            Stopwatch sc = new Stopwatch();
            sc.Start();
            Parallel.ForEach(images, i =>
            {
                string imgPath = Path.Combine(folderPath, $"image{i}.jpeg");
                ResizeImages(imgPath, $"{i}.jpeg");
            });
            sc.Stop();
            Console.WriteLine("Completed processing all images in: "+sc.Elapsed.TotalSeconds);
        }
    }
}
