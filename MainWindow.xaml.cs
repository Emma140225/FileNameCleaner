using System.Windows;

namespace DateinamenBereiniger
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

        #region Button
        private void btn_Berinigen_Click(object sender, RoutedEventArgs e)
        {
            Controller convert = new Controller(tb_Eingabe.Text);
            convert.StartBereinigung();
            tb_Ausgabe.Text = convert.Output;
            btn_Rename.IsEnabled = true;
        }

        private void btn_Rename_Click(object sender, RoutedEventArgs e)
        {
            Controller rename = new Controller(tb_Eingabe.Text);
            rename.StartRename();
            btn_Rename.IsEnabled = false;
        }
        #endregion

        #region Drag&Drop
        private void Eingabe_DragOver(object sender, DragEventArgs e)
        {
            btn_Rename.IsEnabled = false;
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void Eingabe_Drop(object sender, DragEventArgs e)
        {
            btn_Rename.IsEnabled = false;
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files != null && files.Length > 0)
            {
                tb_Eingabe.Text = files[0];
            }
        #endregion
        }
    }
}