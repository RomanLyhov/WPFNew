using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WPF3
{
    internal class Pacient : INotifyPropertyChanged
    {
        private string _Name;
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
        private string _famil;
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
        private string _date;
        public string date
        {
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _datePriem;
        public string datePriem
        {
            get => _datePriem;
            set
            {
                if (_datePriem != value)
                {
                    _datePriem = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _diagnoz;
        public string diagnoz
        {
            get => _diagnoz;
            set
            {
                if (_diagnoz != value)
                {
                    _diagnoz = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _recom;
        public string recom
        {
            get => _recom;
            set
            {
                if (_recom != value)
                {
                    _recom = value;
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
            lastname = string.Empty;
            date = string.Empty;
            datePriem = string.Empty;
            diagnoz = string.Empty;
            recom = string.Empty;
        }
    }
}
