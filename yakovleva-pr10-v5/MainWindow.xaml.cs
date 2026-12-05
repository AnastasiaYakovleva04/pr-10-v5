using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using yakovleva_pr10_v5.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static yakovleva_pr10_v5.Models.Note;
using Path = System.IO.Path;

namespace yakovleva_pr10_v5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Profile> Profiles { get; set; } = new();

        private Profile _selectedProfile;
        private string _originalProfileName = "";
        public Profile SelectedProfile
        {
            get => _selectedProfile;
            set
            {
                _selectedProfile = value;
                if (_selectedProfile != null)
                {
                    AddEditPanel.DataContext = _selectedProfile;
                    _originalProfileName = _selectedProfile.Name;
                }
                else
                {
                    AddEditPanel.DataContext = new Profile();
                    _originalProfileName = "";
                }
            }
        }
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;
            AddEditPanel.DataContext = new Profile();
            LogList.ItemsSource = Logger.Instance.Logs;
        }

        private void NewProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            SelectedProfile = null;
        }

        private void SourceBrowseBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            if (dialog.ShowDialog() == true)
            {
                if (AddEditPanel.DataContext is Profile profile)
                {
                    profile.SourcePath = dialog.FolderName;
                    AddEditPanel.DataContext = null;
                    AddEditPanel.DataContext = profile;
                }
            }
        }

        private void TargetBrowseBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            if (dialog.ShowDialog() == true)
            {
                if (AddEditPanel.DataContext is Profile profile)
                {
                    profile.TargetPath = dialog.FolderName;
                    AddEditPanel.DataContext = null;
                    AddEditPanel.DataContext = profile;
                }
            }
        }

        private void CreateBtn_Click(object sender, RoutedEventArgs e)
        {

            if (AddEditPanel.DataContext is Profile profile)
            {
                if (string.IsNullOrEmpty(profile.Name) || string.IsNullOrEmpty(profile.SourcePath) ||string.IsNullOrEmpty(profile.TargetPath))
                {
                    MessageBox.Show("Все поля должны быть заполнены", "Ошибка");
                    Logger.Instance.Add("Не удалось создать профиль: не все поля заполнены", LogStatus.Error);
                    return;
                }

                bool isNameTaken = Profiles.Any(p => p.Name.Equals(profile.Name) && p.Id != profile.Id);

                if (isNameTaken)
                {
                    MessageBox.Show("Профиль с таким названием уже существует", "Ошибка");
                    Logger.Instance.Add($"Не удалось создать профиль: название {profile.Name} занято", LogStatus.Error);

                    profile.Name = _originalProfileName;

                    int index = Profiles.IndexOf(profile);
                    if (index >= 0)
                    {
                        Profiles.RemoveAt(index);
                        Profiles.Insert(index, profile);

                        SelectedProfile = profile;
                    }
                    return;
                }

                if (profile.Id == Guid.Empty)
                {
                    profile.Id = Guid.NewGuid();
                    Profiles.Add(profile);
                    Logger.Instance.Add($"Создан профиль: {profile.Name}", LogStatus.Info);
                }
                else
                    Logger.Instance.Add($"Профиль обновлен: {profile.Name}", LogStatus.Info);

                SelectedProfile = profile;
            }
        }

        private void DuplicateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfile != null)
            {
                Profile cloned = SelectedProfile.Clone();
                cloned.Name = GenerateUniqueName(SelectedProfile.Name);

                Profiles.Add(cloned);
                Logger.Instance.Add($"Профиль {SelectedProfile.Name} скопирован", LogStatus.Info);
                SelectedProfile = cloned;
            }
            else
                MessageBox.Show("Выберите профиль для дублирования");
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfile == null)
            {
                MessageBox.Show("Выберите профиль для удаления");
                Logger.Instance.Add($"Не удалось выполнить удаление: не выбран профиль", LogStatus.Warning);
                return;
            }
            else
            {
                Logger.Instance.Add($"Удален профиль {SelectedProfile.Name}", LogStatus.Warning);

                Profiles.Remove(SelectedProfile);
                SelectedProfile = null;
            }
        }

        private void CopyBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfile == null)
            {
                MessageBox.Show("Выберите профиль для копирования");
                Logger.Instance.Add($"Не удалось выполнить копирование: не выбран профиль", LogStatus.Warning);
                return;
            }

            string source = SelectedProfile.SourcePath;
            string target = SelectedProfile.TargetPath;

            if (!Directory.Exists(source))
            {
                MessageBox.Show("Исходная папка не существует", "Ошибка");
                Logger.Instance.Add($"Ошибка копирования: исходная папка '{source}' не найдена", LogStatus.Error);
                return;
            }

            if (!Directory.Exists(target))
            {
                try
                {
                    Directory.CreateDirectory(target);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось создать целевую папку; {ex.Message}", "Ошибка");
                    Logger.Instance.Add($"Не удалось создать целевую папку '{target}': {ex.Message}", LogStatus.Error);
                    return;
                }
            }

            int copiedCount = 0;
            int errorCount = 0;

            Logger.Instance.Add($"Копирование профиля '{SelectedProfile.Name}'", LogStatus.Info);

            try
            {
                string[] files = Directory.GetFiles(source, "*.*", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    try
                    {
                        string relativePath = file.Substring(source.Length).TrimStart('\\');
                        string destFile = Path.Combine(target, relativePath);

                        string destDir = Path.GetDirectoryName(destFile);
                        if (!Directory.Exists(destDir))
                            Directory.CreateDirectory(destDir);

                        File.Copy(file, destFile, true);
                        copiedCount++;
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        Logger.Instance.Add($"Не удалось скопировать файл '{Path.GetFileName(file)}': {ex.Message}", LogStatus.Warning);
                    }
                }

                Logger.Instance.Add($"Копирование завершено. Успешно: {copiedCount}, Ошибок: {errorCount}", LogStatus.Info);
                MessageBox.Show($"Копирование завершено\nСкопировано файлов: {copiedCount}\nОшибок: {errorCount}", "Успех");
            }
            catch (Exception ex)
            {
                Logger.Instance.Add($"Оошибка копирования: {ex.Message}", LogStatus.Error);
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            Logger.Instance.Logs.Clear();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt",
                FileName = "log.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                Logger.Instance.SaveToFile(dialog.FileName);
                MessageBox.Show("Журнал сохранен");
            }
        }
        private string GenerateUniqueName(string original)
        {
            string cleanName = original;
            int spaceIndex = original.IndexOf(" (");
            if (spaceIndex > 0)
                cleanName = original.Substring(0, spaceIndex);

            int count = 1;
            foreach (var profile in Profiles)
                if (profile.Name.StartsWith(cleanName))
                    count++;

            return $"{cleanName} ({count})";
        }
    }
}