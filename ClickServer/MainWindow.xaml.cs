using System.IO;
using System.Windows;
using Newtonsoft.Json;

namespace MOKO.ClickServer
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MouseEvents = (MouseVM)this.DataContext;

            StartServer();

            string filename = @"FrontPanelWindowState.cnf";
            //string file_path = @"C:/MOKO SE/Plugins/MOKO Clicker/Settings/FrontPanelWindowState.cnf";
            string directory_path = @"C:/MOKO SE/Plugins/MOKO Clicker/Settings/";
            string FrontPanelWindowState = "standart";

            if (Directory.Exists(directory_path) & File.Exists(directory_path+filename))
            {
                using (FileStream fs = new FileStream(directory_path+filename, FileMode.Open))
                {

                    using (StreamReader sr = new StreamReader(fs))
                    {
                        string confg = sr.ReadToEnd();
                        try
                        {
                            StateWinCfg satateCgf = JsonConvert.DeserializeObject<StateWinCfg>(confg);

                            if (satateCgf != null)
                            {
                                FrontPanelWindowState = satateCgf.FrontPanelWindowState.ToLower();
                            }
                        }
                        catch { }
                    }
                }
            }
            else
            {
                Directory.CreateDirectory(directory_path);

                using (FileStream fs = new FileStream(directory_path+filename, FileMode.Create))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        StateWinCfg satateCgf = new StateWinCfg() { FrontPanelWindowState = "standart" };

                        string cfg = JsonConvert.SerializeObject(satateCgf);
                        sw.Write(cfg);
                    }
                }
            }

            switch (FrontPanelWindowState)
            {
                case "standart":
                    this.WindowState = WindowState.Normal;
                    break;
                case "minimized":
                    this.WindowState = WindowState.Minimized;
                    break;
                case "maximized":
                    this.WindowState = WindowState.Maximized;
                    break;
                default:
                    this.WindowState = WindowState.Normal;
                    break;
            }
        }

        public static MouseVM MouseEvents { get; set; }

        private void StartServer()
        {
            SrvHttp SRV = new SrvHttp(MouseEvents);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void PngPathTb_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
