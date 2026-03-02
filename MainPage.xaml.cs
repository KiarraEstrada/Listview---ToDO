using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
    private ObservableCollection<ToDoClass> toDoList = new ObservableCollection<ToDoClass>();
    private int currentId = 1;
    private ToDoClass? selectedItem = null;
    private bool isFormOpen = false;

    public MainPage()
    {
        InitializeComponent();
        todoLV.ItemsSource = toDoList;
        UpdateEmptyState();
    }

    private void OnFabTapped(object sender, EventArgs e)
    {
        isFormOpen = !isFormOpen;
        formPanel.IsVisible = isFormOpen;
        fabIcon.Text = isFormOpen ? "✕" : "+";

        if (!isFormOpen)
        {
            ClearForm();
            SetAddMode();
        }
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            DisplayAlert("Missing Title", "Please enter a title for your to-do.", "OK");
            return;
        }

        var newItem = new ToDoClass
        {
            id = currentId++,
            title = titleEntry.Text.Trim(),
            detail = detailsEditor.Text?.Trim() ?? string.Empty,
            notes = notesEditor.Text?.Trim() ?? string.Empty,
            isDone = false
        };

        toDoList.Add(newItem);
        ClearForm();
        CloseForm();
        UpdateEmptyState();
    }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedItem == null) return;

        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            DisplayAlert("Missing Title", "Please enter a title for your to-do.", "OK");
            return;
        }

        selectedItem.title = titleEntry.Text.Trim();
        selectedItem.detail = detailsEditor.Text?.Trim() ?? string.Empty;
        selectedItem.notes = notesEditor.Text?.Trim() ?? string.Empty;

        ClearForm();
        SetAddMode();
        CloseForm();
        UpdateEmptyState();
    }

    private void DeleteToDoItem(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        int itemId = int.Parse(btn.ClassId);
        var item = toDoList.FirstOrDefault(t => t.id == itemId);

        if (item != null)
        {
            toDoList.Remove(item);
            if (selectedItem?.id == itemId)
            {
                ClearForm();
                SetAddMode();
                CloseForm();
            }
        }

        UpdateEmptyState();
    }

    private void ToggleDone(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        int itemId = int.Parse(btn.ClassId);
        var item = toDoList.FirstOrDefault(t => t.id == itemId);
        if (item != null)
            item.isDone = !item.isDone;
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        ClearForm();
        SetAddMode();
        CloseForm();
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e) { }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is not ToDoClass tapped) return;

        selectedItem = tapped;
        titleEntry.Text = tapped.title;
        detailsEditor.Text = tapped.detail;
        notesEditor.Text = tapped.notes;

        formTitleLabel.Text = "Edit To-Do";
        addBtn.IsVisible = false;
        editBtn.IsVisible = true;
        cancelBtn.IsVisible = true;

        isFormOpen = true;
        formPanel.IsVisible = true;
        fabIcon.Text = "✕";

        todoLV.SelectedItem = null;
    }

    private void ClearForm()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;
        notesEditor.Text = string.Empty;
        selectedItem = null;
        formTitleLabel.Text = "New To-Do";
    }

    private void SetAddMode()
    {
        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }

    private void CloseForm()
    {
        isFormOpen = false;
        formPanel.IsVisible = false;
        fabIcon.Text = "+";
    }

    private void UpdateEmptyState()
    {
        emptyLabel.IsVisible = toDoList.Count == 0;
    }
}