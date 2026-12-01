using Caliburn.Micro;

namespace KeeperDataModels;

public class UtilityMeterModel : PropertyChangedBase
{
    private double _from;
    public double From
    {
        get => _from;
        set
        {
            if (_from != value)
            {
                _from = value;
                NotifyOfPropertyChange(() => From);
            }
        }
    }

    private double _to;
    public double To
    {
        get => _to;
        set
        {
            if (_to != value)
            {
                _to = value;
                NotifyOfPropertyChange(() => To);
            }
        }
    }

    private double _volume;
    public double Volume
    {
        get => _volume;
        set
        {
            if (_volume != value)
            {
                _volume = value;
                NotifyOfPropertyChange(() => Volume);
            }
        }
    }

    private double _amount;
    public double Amount
    {
        get { return _amount; }
        set
        {
            if (_amount != value)
            {
                _amount = value;
                NotifyOfPropertyChange(() => Amount);
            }
        }
    }
   
    private double _tariff;
    public double Tariff
    {
        get => _tariff;
        set
        {
            if (_tariff != value)
            {
                _tariff = value;
                NotifyOfPropertyChange(() => Tariff);
            }
        }
    }

    private string _comment = string.Empty;
    public string Comment
    {
        get => _comment;
        set
        {
            if (_comment != value)
            {
                _comment = value;
                NotifyOfPropertyChange(() => Comment);
            }
        }
    }
}
