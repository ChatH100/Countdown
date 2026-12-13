using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Countdown.Models;

public class CountdownSettings : ObservableRecipient
{
    private string _examName = "期末考试";
    private DateTimeOffset? _examDate = new(DateTime.Today.AddDays(30));
    private string _nextExamName = "";
    private DateTimeOffset? _nextExamDate;
    private int _carouselIntervalSeconds = 5;

    /// <summary>
    /// 当前考试的名称。
    /// </summary>
    public string ExamName
    {
        get => _examName;
        set
        {
            if (value == _examName) return;
            _examName = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 当前考试的日期。
    /// </summary>
    public DateTimeOffset? ExamDate
    {
        get => _examDate;
        set
        {
            if (value == _examDate) return;
            _examDate = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 下一场考试的名称，可留空。
    /// </summary>
    public string NextExamName
    {
        get => _nextExamName;
        set
        {
            if (value == _nextExamName) return;
            _nextExamName = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 下一场考试的日期。留空时，当前考试结束后组件将不再显示。
    /// </summary>
    public DateTimeOffset? NextExamDate
    {
        get => _nextExamDate;
        set
        {
            if (value == _nextExamDate) return;
            _nextExamDate = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 轮播切换间隔（秒）。
    /// </summary>
    public int CarouselIntervalSeconds
    {
        get => _carouselIntervalSeconds;
        set
        {
            if (value == _carouselIntervalSeconds) return;
            _carouselIntervalSeconds = value;
            OnPropertyChanged();
        }
    }
}
