using System.Windows;
using Caliburn.Micro;

namespace KeeperDataModels;

public class DurationModel : PropertyChangedBase
{
    private bool _isPerpetual;
    public bool IsPerpetual
    {
        get => _isPerpetual;
        set
        {
            if (value == _isPerpetual) return;
            _isPerpetual = value;
            NotifyOfPropertyChange();
            NotifyOfPropertyChange(nameof(ValueVisibility));
        }
    } // term-less

    public int Value { get; set; }
    public Durations Scale { get; set; }

    public Visibility ValueVisibility => IsPerpetual ? Visibility.Hidden : Visibility.Visible;
   

    public DurationModel()
    {
        IsPerpetual = true;
    }

    public DurationModel(int value, Durations scale)
    {
        Value = value;
        Scale = scale;
        IsPerpetual = false;
    }

    public override string ToString()
    {
        if (IsPerpetual) return "не ограничен";
        switch (Scale)
        {
            case Durations.Years: return $"{Value} {Value.YearsNumber()}";
            case Durations.Months: return $"{Value} {Value.MonthsNumber()}";
            case Durations.Days: return $"{Value} {Value.DaysNumber()}";

            default: return "неправильные единицы";
        }
    }

    public string ToRussianString(bool isDuration = true)
    {
        if (IsPerpetual)
        {
            return isDuration ? "Бессрочно" : "Однократно";
        }
        else
        {
            string scaleStr = Scale switch
            {
                Durations.Years => Value.YearsNumber(),
                Durations.Months => Value.MonthsNumber(),
                Durations.Days => Value.DaysNumber(),
                Durations.Hours => Value.HoursNumber(),
                Durations.Minutes => Value.MinutesNumber(),
                Durations.Seconds => Value.SecondsNumber(),
                _ => Scale.ToString()
            };
            return $"{Value} {scaleStr}";
        }
    }

    // Duration or Repetition
    public string Dump(bool isDuration = true)
    {
        if (IsPerpetual)
        {
            return isDuration ? "Perpetual" : "Once";
        }
        else
        {
            return Value + "-" + Scale;
        }
    }

    public DurationModel FromString(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return new DurationModel();
        }

        if (s.Equals("Perpetual", StringComparison.OrdinalIgnoreCase) || s.Equals("Once", StringComparison.OrdinalIgnoreCase))
        {
            IsPerpetual = true;
            return this;
        }

        var ss = s.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
        IsPerpetual = false;
        Value = int.Parse(ss[0]);
        Scale = (Durations)Enum.Parse(typeof(Durations), ss[1]);
        return this;
    }


    public DateTime AddTo(DateTime start)
    {
        if (IsPerpetual) return DateTime.MaxValue;
        switch (Scale)
        {
            case Durations.Years: return start.AddYears(Value);
            case Durations.Months: return start.AddMonths(Value);
            case Durations.Days: return start.AddDays(Value);
            case Durations.Hours: return start.AddHours(Value);
            case Durations.Minutes: return start.AddMinutes(Value);
            case Durations.Seconds: return start.AddSeconds(Value);

            default: return start; // impossible
        }
    }

    public DurationModel Clone()
    {
        return (DurationModel)MemberwiseClone();
    }
}
