using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF3
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public class Data
        {
            public string FileName { get; set; } = string.Empty;
            public string Filepassword { get; set; } = string.Empty;
        }

        public Data credentials = new Data();
        private Doctor currentDoctor = new Doctor();
        private string doctorPath = @"C:\Users\Жека\Desktop\WPF3\Doctor";
        private string patientPath = @"C:\Users\Жека\Desktop\WPF3\Pacient";

        private int _doctCount;
        public int doctCount
        {
            get => _doctCount;
            set
            {
                _doctCount = value;
                OnPropertyChanged();
            }
        }

        private int _PaCount;
        public int PaCount
        {
            get => _PaCount;
            set
            {
                _PaCount = value;
                OnPropertyChanged();
            }
        }
        private string _PacId;
        public string PacId
        {
            get => _PacId;
            set
            {
                _PacId = value;
                OnPropertyChanged();
            }
        }

        

       

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Count();
        }


        //регистрация
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var doc = (Doctor)Resources["doc"];

            if (doc.password != doc.con)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (string.IsNullOrWhiteSpace(doc.Name) ||
                string.IsNullOrWhiteSpace(doc.famil) ||
                string.IsNullOrWhiteSpace(doc.password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            string filepath = @"C:\Users\Жека\Desktop\WPF3\Doctor";
            int curr = 1;
            while (File.Exists(System.IO.Path.Combine(filepath, $"D_{curr:D5}.json")))
            {
                curr++;
            }
            string file = System.IO.Path.Combine(filepath, $"D_{curr:D5}.json");
            File.WriteAllText(file, JsonSerializer.Serialize(doc));
            doc.Clear();
            Count();
        }

        //запись
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var pac = (Pacient)Resources["pac"];
            
            string filepath = @"C:\Users\Жека\Desktop\WPF3\Pacient";
            int curr = 1;
            while (File.Exists(System.IO.Path.Combine(filepath, $"P_{curr:D7}.json")))
            {
                curr++;
            }
            string file = System.IO.Path.Combine(filepath, $"P_{curr:D7}.json");
            var Json = JsonSerializer.Serialize(pac);
            File.WriteAllText(file, Json);
            string save = File.ReadAllText(file);
            Pacient saved = JsonSerializer.Deserialize<Pacient>(save);
            var infopac = (Pacient)Resources["infopac"];
            infopac.Name = saved.Name;
            infopac.famil = saved.famil;
            infopac.lastname = saved.lastname;
            infopac.date = saved.date;
            infopac.datePriem = saved.datePriem;
            infopac.diagnoz = saved.diagnoz;
            infopac.recom = saved.recom;
            pac.Name = string.Empty;
            pac.famil = string.Empty;
            pac.lastname = string.Empty;
            pac.date = null;
            pac.datePriem = null;
            pac.diagnoz = string.Empty;
            pac.recom = string.Empty;
            Count();
        }

        //вход
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            string filepath = @"C:\Users\Жека\Desktop\WPF3\Doctor";
            string filename = $"{credentials.FileName}.json";
            string path = System.IO.Path.Combine(filepath, filename);

            try
            {
                if (File.Exists(path))
                {
                    string st = File.ReadAllText(path);
                    Doctor data = JsonSerializer.Deserialize<Doctor>(st);
                    if (data?.password == credentials.Filepassword)
                    {
                        currentDoctor.Name = data.Name;
                        currentDoctor.famil = data.famil;
                        currentDoctor.lastname = data.lastname;
                        currentDoctor.Special = data.Special;
                        currentDoctor.password = data.password;
                        
                        MessageBox.Show("Успешный вход");
                    }
                    else
                    {
                        MessageBox.Show("Неверные данные");
                    }
                }
                else
                {
                    MessageBox.Show("Неверные данные");
                }
            }
            catch
            {
                MessageBox.Show("Пользователь не найден");
            }

        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        //подсчет сколько кого 
        private void Count()
        {
            doctCount = 0;
            for (int i = 1; File.Exists(System.IO.Path.Combine(doctorPath, $"D_{i:D5}.json")); i++)
            {
                doctCount = i;
            }
            PaCount = 0;
            for (int i = 1; File.Exists(System.IO.Path.Combine(patientPath, $"P_{i:D7}.json")); i++)
            {
                PaCount = i;
            }
        }

        //поиск
        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            string searchId = PacId.Trim();
            string filePath = System.IO.Path.Combine(patientPath, searchId + ".json");
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Pacient foun = JsonSerializer.Deserialize<Pacient>(json);
                var fo = (Pacient)Resources["fo"];
                fo.Name = foun.Name;
                fo.famil = foun.famil;
                fo.lastname = foun.lastname;
                fo.date = foun.date;
                fo.datePriem = foun.datePriem;
                fo.diagnoz = foun.diagnoz;
                fo.recom = foun.recom;
                MessageBox.Show("Пациент найден");
            }
        }
    }
}