using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WPF3
{
    class Doctor : INotifyPropertyChanged
    {
        private  string _Name ;
        public string Name
        {
            get => _Name;
            set
            {
                if (_Name != value)
                {
                    _Name = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _famil ;
        public string famil
        {
            get => _famil;
            set
            {
                if (_famil != value)
                {
                    _famil = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _lastname;
        public string lastname
        {
            get => _lastname;
            set
            {
                if (_lastname != value)
                {
                    _lastname = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _Special;
        public string Special
        {
            get => _Special;
            set
            {
                if (_Special != value)
                {
                    _Special = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _password ;
        public string password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                }
            }
        }
        
       private string _con;

        public string con
        {
            get => _con;
            set
            {
                if (_con != value)
                {
                    _con = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public void Clear()
        {
            Name = string.Empty;
            famil = string.Empty;
            lastname= string.Empty;
            Special= string.Empty;
            password= string.Empty;
            con = string.Empty;
        }
    }
}

