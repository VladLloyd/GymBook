using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using GymBook.Desktop.Models;
using GymBook.Desktop.Services;

namespace GymBook.Desktop;

public partial class MainWindow : Window
{
    private readonly ApiClient _api = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadUsers();
    }

    private void Tab_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || rb.Tag is null) return;
        var idx = int.Parse(rb.Tag.ToString()!);
        UsersPanel.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
        TrainingsPanel.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;
        RegistrationsPanel.Visibility = idx == 2 ? Visibility.Visible : Visibility.Collapsed;
        HeaderTitle.Text = idx switch
        {
            0 => "Пользователи",
            1 => "Тренировки",
            2 => "Записи клиентов",
            _ => "GymBook"
        };

        switch (idx)
        {
            case 1: _ = LoadTrainings(); break;
            case 2: _ = LoadRegistrationsAndCombos(); break;
        }
    }

    private async void LoadUsers_Click(object sender, RoutedEventArgs e) => await LoadUsers();

    private async Task LoadUsers()
    {
        try
        {
            var users = await _api.GetUsers();
            UsersGrid.ItemsSource = users;
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (UsersGrid.SelectedItem is UserDto u)
        {
            EditFullName.Text = u.FullName;
            EditEmail.Text = u.Email;
            EditPassword.Password = "";
        }
    }

    private async void CreateUser_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _api.CreateUser(NewEmail.Text, NewPassword.Password, NewFullName.Text);
            NewEmail.Text = NewFullName.Text = "";
            NewPassword.Password = "";
            await LoadUsers();
            Info("Пользователь создан");
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void UpdateUser_Click(object sender, RoutedEventArgs e)
    {
        if (UsersGrid.SelectedItem is not UserDto u)
        {
            Info("Выберите пользователя в таблице");
            return;
        }
        try
        {
            await _api.UpdateUser(
                u.Id,
                string.IsNullOrWhiteSpace(EditEmail.Text) ? null : EditEmail.Text,
                string.IsNullOrWhiteSpace(EditPassword.Password) ? null : EditPassword.Password,
                string.IsNullOrWhiteSpace(EditFullName.Text) ? null : EditFullName.Text);
            await LoadUsers();
            Info("Сохранено");
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void DeleteUser_Click(object sender, RoutedEventArgs e)
    {
        if (UsersGrid.SelectedItem is not UserDto u)
        {
            Info("Выберите пользователя в таблице");
            return;
        }
        if (MessageBox.Show(
            $"Удалить пользователя «{u.FullName}»?\nЭто удалит его учётку и все его записи.",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning)
            != MessageBoxResult.Yes) return;

        try
        {
            await _api.DeleteUser(u.Id);
            await LoadUsers();
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void LoadTrainings_Click(object sender, RoutedEventArgs e) => await LoadTrainings();

    private async Task LoadTrainings()
    {
        try
        {
            var list = await _api.GetTrainings();
            TrainingsGrid.ItemsSource = list;
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private void TrainingsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TrainingsGrid.SelectedItem is TrainingDto t)
        {
            EditTrainingName.Text = t.TrainingName;
            EditTrainerName.Text = t.TrainerName;
            EditTrainingDate.Text = t.StartsAt.ToString("dd.MM.yyyy");
            EditTrainingTime.Text = t.StartsAt.ToString("HH:mm");
        }
    }

    private DateTime? ParseDateTime(string date, string time)
    {
        if (DateTime.TryParseExact($"{date.Trim()} {time.Trim()}",
            "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt;
        return null;
    }

    private async void CreateTraining_Click(object sender, RoutedEventArgs e)
    {
        var dt = ParseDateTime(NewTrainingDate.Text, NewTrainingTime.Text);
        if (dt is null)
        {
            Info("Неверный формат даты или времени.\nПример: 15.05.2026 и 18:30");
            return;
        }
        try
        {
            await _api.CreateTraining(NewTrainingName.Text, NewTrainerName.Text, dt.Value);
            NewTrainingName.Text = NewTrainerName.Text = NewTrainingDate.Text = NewTrainingTime.Text = "";
            await LoadTrainings();
            Info("Тренировка создана");
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void UpdateTraining_Click(object sender, RoutedEventArgs e)
    {
        if (TrainingsGrid.SelectedItem is not TrainingDto t)
        {
            Info("Выберите тренировку");
            return;
        }
        var dt = ParseDateTime(EditTrainingDate.Text, EditTrainingTime.Text);
        if (dt is null)
        {
            Info("Неверный формат даты или времени");
            return;
        }
        try
        {
            await _api.UpdateTraining(t.Id, EditTrainingName.Text, EditTrainerName.Text, dt.Value);
            await LoadTrainings();
            Info("Сохранено");
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void DeleteTraining_Click(object sender, RoutedEventArgs e)
    {
        if (TrainingsGrid.SelectedItem is not TrainingDto t)
        {
            Info("Выберите тренировку");
            return;
        }
        if (MessageBox.Show($"Удалить тренировку «{t.TrainingName}»?\nВсе записи на неё будут отменены.",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning)
            != MessageBoxResult.Yes) return;

        try
        {
            await _api.DeleteTraining(t.Id);
            await LoadTrainings();
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void LoadRegistrations_Click(object sender, RoutedEventArgs e) =>
        await LoadRegistrationsAndCombos();

    private async Task LoadRegistrationsAndCombos()
    {
        try
        {
            var regs = await _api.GetRegistrations();
            RegistrationsGrid.ItemsSource = regs;

            var users = await _api.GetUsers();
            var trainings = await _api.GetTrainings();
            RegUserCombo.ItemsSource = users;
            RegTrainingCombo.ItemsSource = trainings;
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void CreateRegistration_Click(object sender, RoutedEventArgs e)
    {
        if (RegUserCombo.SelectedValue is null || RegTrainingCombo.SelectedValue is null)
        {
            Info("Выберите клиента и тренировку");
            return;
        }
        try
        {
            await _api.CreateRegistration(
                (long)RegUserCombo.SelectedValue,
                (long)RegTrainingCombo.SelectedValue);
            await LoadRegistrationsAndCombos();
            Info("Клиент записан");
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private async void DeleteRegistration_Click(object sender, RoutedEventArgs e)
    {
        if (RegistrationsGrid.SelectedItem is not RegistrationDto r)
        {
            Info("Выберите запись в таблице");
            return;
        }
        if (MessageBox.Show($"Отменить запись клиента {r.UserName} на «{r.TrainingName}»?",
            "Подтверждение", MessageBoxButton.YesNo)
            != MessageBoxResult.Yes) return;

        try
        {
            await _api.DeleteRegistration(r.Id);
            await LoadRegistrationsAndCombos();
        }
        catch (Exception ex)
        {
            Error(ex);
        }
    }

    private static void Info(string msg) =>
        MessageBox.Show(msg, "GymBook", MessageBoxButton.OK, MessageBoxImage.Information);

    private static void Error(Exception ex) =>
        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
}
