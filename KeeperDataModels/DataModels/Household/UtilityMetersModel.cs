
using Caliburn.Micro;

namespace KeeperDataModels;

public class UtilityMetersModel : PropertyChangedBase
{
    public int Id { get; set; } //PK

    private DateTime _readingsDate;
    public DateTime ReadingsDate
    {
        get => _readingsDate;
        set
        {
            if (_readingsDate != value)
            {
                _readingsDate = value;
                NotifyOfPropertyChange(() => ReadingsDate);
            }
        }
    }

    private UtilityMeterModel _coldWater = new();
    public UtilityMeterModel ColdWater
    {
        get => _coldWater;
        set
        {
            if (_coldWater != value)
            {
                _coldWater = value;
                NotifyOfPropertyChange(() => ColdWater);
            }
        }
    }

    public string ColdWaterStr => $"Хол.вода: {ColdWater.To:#,0.#} - {ColdWater.From:#,0.#} = {ColdWater.Volume:#,0.##} м³";

    private UtilityMeterModel _hotWater = new();
    public UtilityMeterModel HotWater
    {
        get => _hotWater;
        set
        {
            if (_hotWater != value)
            {
                _hotWater = value;
                NotifyOfPropertyChange(() => HotWater);
            }
        }
    }

    public string HotWaterStr => $"Гор.вода: {HotWater.To:#,0.#} - {HotWater.From:#,0.#} = {HotWater.Volume:#,0.##} м³";
}
