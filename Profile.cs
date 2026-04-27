using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace tryout
{
    class Profile : INotifyPropertyChanged
    {
        public string? _name;
        public string? _age;
        public object? _country;
        public bool _isStudent;

        public string? Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public string? Age
        {
            get => _age;
            set => SetField(ref _age, value);
        }

        public object? Country
        {
            get => _country;
            set => SetField(ref _country, value);
        }

        public bool IsStudent
        {
            get => _isStudent;
            set => SetField(ref _isStudent, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void SetField<T>(ref T field, T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
