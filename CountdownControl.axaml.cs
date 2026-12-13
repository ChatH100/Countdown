using System;
using System.Collections.Generic;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using Countdown.Models;

namespace Countdown;

[ComponentInfo(
    "465E8717-B9BF-46DB-B78D-57958F5AE6D3",
    "考试倒计时",
    "\uE751",
    "轮播显示考试倒计时；考试结束后自动隐藏，设置下一场考试后继续显示")]
public partial class CountdownControl : ComponentBase<CountdownSettings>
{
    private readonly DispatcherTimer _carouselTimer = new();
    private int _slideIndex;

    public CountdownControl()
    {
        InitializeComponent();
        _carouselTimer.Tick += CarouselTimerOnTick;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (Settings is not null)
        {
            Settings.PropertyChanged += SettingsOnPropertyChanged;
        }

        UpdateInterval();
        UpdateCarousel(false);
        _carouselTimer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _carouselTimer.Stop();

        if (Settings is not null)
        {
            Settings.PropertyChanged -= SettingsOnPropertyChanged;
        }

        base.OnDetachedFromVisualTree(e);
    }

    private void CarouselTimerOnTick(object? sender, EventArgs e) => UpdateCarousel(true);

    private void SettingsOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CountdownSettings.CarouselIntervalSeconds))
        {
            UpdateInterval();
            return;
        }

        UpdateCarousel(false);
    }

    private void UpdateInterval()
    {
        var seconds = Settings?.CarouselIntervalSeconds ?? 5;
        _carouselTimer.Interval = TimeSpan.FromSeconds(Math.Clamp(seconds, 1, 300));
    }

    private void UpdateCarousel(bool advance)
    {
        if (Settings is null)
        {
            IsVisible = false;
            return;
        }

        var activeExam = GetActiveExam();
        if (activeExam is null)
        {
            // 考试已结束且没有设置下一场考试：停止显示。
            IsVisible = false;
            Carousel.Content = null;
            _slideIndex = 0;
            return;
        }

        var slides = BuildSlides(activeExam.Value);
        if (slides.Count == 0)
        {
            IsVisible = false;
            Carousel.Content = null;
            return;
        }

        if (advance)
        {
            _slideIndex = (_slideIndex + 1) % slides.Count;
        }
        else
        {
            _slideIndex = 0;
        }

        IsVisible = true;
        Carousel.Content = slides[_slideIndex];
    }

    private ActiveExam? GetActiveExam()
    {
        if (Settings is null)
        {
            return null;
        }

        var today = DateTime.Today;

        if (Settings.ExamDate is { } examDate && examDate.Date >= today)
        {
            return new ActiveExam(Settings.ExamName, examDate);
        }

        if (Settings.NextExamDate is { } nextExamDate && nextExamDate.Date >= today)
        {
            return new ActiveExam(Settings.NextExamName, nextExamDate);
        }

        return null;
    }

    private static List<string> BuildSlides(ActiveExam exam)
    {
        var slides = new List<string>();

        var name = exam.Name?.Trim();
        if (!string.IsNullOrEmpty(name))
        {
            slides.Add(name);
        }

        slides.Add(GetCountdownText(exam.Date));
        return slides;
    }

    private static string GetCountdownText(DateTimeOffset examDate)
    {
        var days = (examDate.Date - DateTime.Today).Days;
        return days switch
        {
            > 0 => $"考试倒计时：{days} 天",
            0 => "考试就在今天",
            _ => string.Empty
        };
    }

    private readonly record struct ActiveExam(string Name, DateTimeOffset Date);
}
