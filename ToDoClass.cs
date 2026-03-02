namespace MauiApp1;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class ToDoClass : INotifyPropertyChanged
{
    public ToDoClass() { }

    int _id;
    string _title = string.Empty;
    string _detail = string.Empty;
    string _notes = string.Empty;
    bool _isDone;

    public int id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(nameof(id)); }
    }

    public string title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(nameof(title)); }
    }

    public string detail
    {
        get => _detail;
        set { _detail = value; OnPropertyChanged(nameof(detail)); }
    }

    public string notes
    {
        get => _notes;
        set { _notes = value; OnPropertyChanged(nameof(notes)); OnPropertyChanged(nameof(hasNotes)); }
    }

    public bool isDone
    {
        get => _isDone;
        set
        {
            _isDone = value;
            OnPropertyChanged(nameof(isDone));
            OnPropertyChanged(nameof(statusIcon));
            OnPropertyChanged(nameof(titleColor));
            OnPropertyChanged(nameof(subTextColor));
            OnPropertyChanged(nameof(titleStyle));
            OnPropertyChanged(nameof(titleDecoration));
        }
    }

    // Computed display properties
    public string statusIcon => isDone ? "✅" : "⬜";
    public bool hasNotes => !string.IsNullOrWhiteSpace(notes);

    // Strikethrough + color when done
    public TextDecorations titleDecoration => isDone ? TextDecorations.Strikethrough : TextDecorations.None;
    public string titleColor => isDone ? "#A0AEC0" : "#2D3748";
    public string subTextColor => isDone ? "#CBD5E0" : "#718096";
    public string titleStyle => isDone ? "None" : "Bold";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        OnPropertyChanged(propertyName);
        return true;
    }
}