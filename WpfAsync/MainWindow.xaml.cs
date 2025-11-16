using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfAsync
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        //public async Task Copy()
        //{
            
        //}

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var path = "test.txt";
            var text = "Hello world!";
            byte[] bytes = Encoding.UTF8.GetBytes(text);

            CreateFile(path);

            var threadCount = 3;
            var batchSize = bytes.Length / threadCount + 1;

            var threads = new List<Thread>();
            for (int i = 0; i < threadCount - 1; i++)
            {
                var value = i;
                var thread = new Thread(() => WriteBytes(path,
                    batchSize * value,
                    batchSize * (value + 1),
                    bytes));
                threads.Add(thread);
            }
            var lastThread = new Thread(() => WriteBytes(path,
                batchSize * (threadCount - 1),
                bytes.Length,
                bytes));
            threads.Add(lastThread);

            foreach (var item in threads)
            {
                item.Start();
            }
        }

        private void CreateFile(string path)
        {
            using var stream = new FileStream(path, FileMode.Create);
        }

        private void WriteBytes(string targetPath, int startByte, int endByte, byte[] bytes)
        {
            using var fileStream = new FileStream(targetPath, FileMode.Open, FileAccess.Write, FileShare.Write);

            var bytesSize = endByte - startByte;

            fileStream.Seek(startByte, SeekOrigin.Begin);
            fileStream.Write(bytes, startByte, bytesSize);
        }
    }
}