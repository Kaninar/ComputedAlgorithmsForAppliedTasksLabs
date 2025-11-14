using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CalculatorSLAE;

public class MatrixCell : INotifyPropertyChanged
{
    private int _value;
    public int Value
    {
        get => _value;
        set
        {
            _value = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
