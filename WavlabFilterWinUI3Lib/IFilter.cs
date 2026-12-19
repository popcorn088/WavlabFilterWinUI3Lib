using System.Collections.ObjectModel;

namespace WavlabFilterWinUI3Lib
{
    public interface IFilter
    {
        ObservableCollection<double> NumCoefs { get; }
        ObservableCollection<double> DenCoefs { get; }
        double Delay { get; }
        int Length { get; }
    }
}
