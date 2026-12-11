using System.Collections.ObjectModel;

namespace WavlabFilterWinUI3Lib
{
    public interface IFilter
    {
        ObservableCollection<double> NumCoefs { get; }
        ObservableCollection<double> DenCoefs { get; }
        int Delay { get; }
        int Length { get; }
    }
}
