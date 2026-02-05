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
    public partial class MainWindow : Window
    {
		Random random = new Random();

		public MainWindow()
        {
            InitializeComponent();

			Tabla();
			SetupBabu("rook.png");
		}

		private void Tabla()
		{
			for (int i = 0; i < 8; i++)
			{
				tabla.RowDefinitions.Add(new RowDefinition());
				tabla.ColumnDefinitions.Add(new ColumnDefinition());
			}

			for (int row = 0; row < 8; row++)
			{
				for (int col = 0; col < 8; col++)
				{
					var square = new Rectangle
					{
						Fill = (row + col) % 2 == 0 ? Brushes.Beige : Brushes.Brown
					};

					Grid.SetRow(square, row);
					Grid.SetColumn(square, col);
					tabla.Children.Add(square);
				}
			}
		}

		private void SetupBabu(string babu)
		{
			int row = random.Next(0, 8);
			int col = random.Next(0, 8);

			Image babuKep = new Image
			{
				Source = new BitmapImage(new Uri($"./{babu}")),
				Width = 50,
				Height = 50
			};

			Grid.SetRow(babuKep, row);
			Grid.SetColumn(babuKep, col);
			tabla.Children.Add(babuKep);
		}
	}
}