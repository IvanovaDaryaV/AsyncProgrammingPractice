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

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CancellationTokenSource _cts = new();
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closed += (_, _) => _cts.Cancel();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await MeasureTakenBytesAsync(_cts.Token);
            }
            catch (OperationCanceledException) { }
        }

        public async Task<object[]> CreateObjectsAsync(int objectCount, CancellationToken cancellationToken)
        {
            var arr = new object[objectCount];

            for (int i = 0; i < objectCount; i++)
            {
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
                arr[i] = new object();
            }

            txtOutput.Text = $"Количество созданных объектов в массиве: {objectCount}";

            return arr;
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            await CreateObjectsAsync(250, CancellationToken.None);
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            await CreateObjectsAsync(400, CancellationToken.None);
        }

        private async void Button_Click_2(object sender, RoutedEventArgs e)
        {
            await CreateObjectsAsync(1000, CancellationToken.None);
        }

        private async Task MeasureTakenBytesAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
                txtBytes.Text = $"Количество занятых байт на куче: {GC.GetTotalMemory(false).ToString()}";
            }
        }
    }
}