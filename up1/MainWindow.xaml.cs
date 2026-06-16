using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using up1.data;
using up1.models;

namespace up1
{
    public partial class MainWindow : Window
    {
        private AppDbContex db;
        private User currentUser;
        public MainWindow(User user)
        {
            InitializeComponent();
            db = new AppDbContex();
            db.Database.EnsureCreated();
            currentUser = user;
            bool isAdmin = currentUser != null && currentUser.Login == "admin";

            TabUsers.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = Visibility.Visible;
            DeleteButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            EditButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadDoctors();
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTabControl.SelectedItem == null) return;
            string tab = ((TabItem)MainTabControl.SelectedItem).Header.ToString();
            switch (tab)
            {
                case "Врачи": LoadDoctors(); break;
                case "Пациенты": LoadPatients(); break;
                case "Программы": LoadPrograms(); break;
                case "Шкалы": LoadScales(); break;
                case "Реабилитации": LoadRehabilitations(); break;
                case "Оценки": LoadScores(); break;
                case "Сводка_Эфективности": LoadSummary(); break;
                case "Пользователи": LoadUsers(); break;
            }
        }

        private void LoadDoctors()
        {
            MainDataGrid.ItemsSource = db.Doctors.Select(d => new
            {
                d.Id,
                Фамилия = d.LastName,
                Имя = d.FirstName,
                Отчество = d.MiddleName,
                Специализация = d.Specialization
            }).ToList();
        }

        private void LoadPatients()
        {
            MainDataGrid.ItemsSource = db.Patients.Select(p => new
            {
                p.Id,
                Фамилия = p.LastName,
                Имя = p.FirstName,
                Отчество = p.MiddleName,
                ГодРождения = p.BirthYear
            }).ToList();
        }

        private void LoadPrograms()
        {
            MainDataGrid.ItemsSource = db.Programs.Select(p => new
            {
                p.Id,
                Название = p.Name,
                КоличествоДней = p.Days
            }).ToList();
        }

        private void LoadScales()
        {
            MainDataGrid.ItemsSource = db.Scales.Select(s => new
            {
                s.Id,
                Название = s.Name,
                Единица = s.Unit,
                МинБалл = s.MinScore,
                МаксБалл = s.MaxScore
            }).ToList();
        }

        private void LoadUsers()
        {
            MainDataGrid.ItemsSource = db.Users.Select(u => new
            {
                u.Id,
                Логин = u.Login,
                Пароль = u.Password
            }).ToList();
        }

        private void LoadRehabilitations()
        {
            MainDataGrid.ItemsSource = db.Rehabilitations.Select(r => new
            {
                r.Id,
                Программа = r.Program.Name,
                Пациент = r.Patient.LastName + " " + r.Patient.FirstName + " " + r.Patient.MiddleName,
                Врач = r.Doctor.Specialization + " " + r.Doctor.LastName,
                ДатаНачала = r.StartDate.ToString("yyyy-MM-dd"),
                ДатаОкончания = r.EndDate.ToString("yyyy-MM-dd")
            }).ToList();
        }

        private void LoadScores()
        {
            MainDataGrid.ItemsSource = db.Assessments.Select(a => new
            {
                a.Id,
                Программа = a.Rehabilitation.Program.Name,
                Пациент = a.Rehabilitation.Patient.LastName + " " + a.Rehabilitation.Patient.FirstName,
                Шкала = a.Scale.Name,
                Улучшение = a.IsImproved,
                БаллДо = a.ScoreBefore,
                БаллПосле = a.ScoreAfter
            }).ToList();
        }

        private void LoadSummary()
        {
            if (!db.Assessments.Any()) { MainDataGrid.ItemsSource = null; return; }
            MainDataGrid.ItemsSource = db.Assessments
                .Where(a => a.Rehabilitation != null)
                .GroupBy(a => new { Программа = a.Rehabilitation.Program.Name, Шкала = a.Scale.Name })
                .Select(g => new
                {
                    Программа = g.Key.Программа,
                    Шкала = g.Key.Шкала,
                    Всего = g.Count(),
                    Улучшений = g.Count(a => a.IsImproved),
                    БезУлучшений = g.Count(a => !a.IsImproved),
                    ПроцентУлучшения = g.Count(a => a.IsImproved) * 100 / g.Count(),
                    СредняяДельта = g.Average(a => a.ScoreAfter - a.ScoreBefore)
                })
                .OrderByDescending(x => x.ПроцентУлучшения).ThenByDescending(x => x.СредняяДельта).ToList();
        }

        private bool Validate(string field, string name, bool isInt = false, int min = 0, int max = int.MaxValue)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                MessageBox.Show($"Поле '{name}' обязательно!");
                return false;
            }
            if (isInt)
            {
                if (!int.TryParse(field, out int val))
                {
                    MessageBox.Show($"Поле '{name}' должно быть числом!");
                    return false;
                }
                if (val < min || val > max)
                {
                    MessageBox.Show($"Поле '{name}' должно быть от {min} до {max}!");
                    return false;
                }
            }
            return true;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string tab = ((TabItem)MainTabControl.SelectedItem).Header.ToString();
                var win = new Window { Width = 450, Height = 400, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
                var stack = new StackPanel { Margin = new Thickness(10) };
                var boxes = new List<TextBox>();

                if (tab == "Реабилитации")
                {
                    win.Title = "Добавить реабилитацию";
                    var cmbPatient = new ComboBox { Height = 30, DisplayMemberPath = "LastName", SelectedValuePath = "Id", ItemsSource = db.Patients.ToList() };
                    var cmbDoctor = new ComboBox { Height = 30, DisplayMemberPath = "LastName", SelectedValuePath = "Id", ItemsSource = db.Doctors.ToList() };
                    var cmbProgram = new ComboBox { Height = 30, DisplayMemberPath = "Name", SelectedValuePath = "Id", ItemsSource = db.Programs.ToList() };
                    var txtStart = new TextBox();
                    var txtEnd = new TextBox();

                    stack.Children.Add(new TextBlock { Text = "Пациент:" }); stack.Children.Add(cmbPatient);
                    stack.Children.Add(new TextBlock { Text = "Врач:" }); stack.Children.Add(cmbDoctor);
                    stack.Children.Add(new TextBlock { Text = "Программа:" }); stack.Children.Add(cmbProgram);
                    stack.Children.Add(new TextBlock { Text = "Дата начала (ГГГГ-ММ-ДД):" }); stack.Children.Add(txtStart);
                    stack.Children.Add(new TextBlock { Text = "Дата окончания (ГГГГ-ММ-ДД):" }); stack.Children.Add(txtEnd);

                    var btn = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                    btn.Click += (s2, a2) =>
                    {
                        if (cmbPatient.SelectedItem == null || cmbDoctor.SelectedItem == null || cmbProgram.SelectedItem == null) { MessageBox.Show("Заполните все поля!"); return; }
                        if (!DateTime.TryParse(txtStart.Text, out DateTime start)) { MessageBox.Show("Неверная дата начала!"); return; }
                        if (!DateTime.TryParse(txtEnd.Text, out DateTime end)) { MessageBox.Show("Неверная дата окончания!"); return; }
                        if (start > end) { MessageBox.Show("Дата начала не может быть позже даты окончания!"); return; }

                        db.Rehabilitations.Add(new Rehabilitation
                        {
                            PatientId = (int)cmbPatient.SelectedValue,
                            DoctorId = (int)cmbDoctor.SelectedValue,
                            ProgramId = (int)cmbProgram.SelectedValue,
                            StartDate = start,
                            EndDate = end
                        });
                        db.SaveChanges(); LoadRehabilitations(); win.Close();
                        MessageBox.Show("Реабилитация добавлена!");
                    };
                    stack.Children.Add(btn);
                }
                else if (tab == "Оценки")
                {
                    win.Title = "Добавить оценку";
                    var cmbRehab = new ComboBox { Height = 30, DisplayMemberPath = "Id", SelectedValuePath = "Id", ItemsSource = db.Rehabilitations.ToList() };
                    var cmbScale = new ComboBox { Height = 30, DisplayMemberPath = "Name", SelectedValuePath = "Id", ItemsSource = db.Scales.ToList() };
                    var cmbImproved = new ComboBox { Height = 30 };
                    cmbImproved.Items.Add("true"); cmbImproved.Items.Add("false"); cmbImproved.SelectedIndex = 0;
                    var txtBefore = new TextBox(); var txtAfter = new TextBox();

                    stack.Children.Add(new TextBlock { Text = "Реабилитация:" }); stack.Children.Add(cmbRehab);
                    stack.Children.Add(new TextBlock { Text = "Шкала:" }); stack.Children.Add(cmbScale);
                    stack.Children.Add(new TextBlock { Text = "Улучшение:" }); stack.Children.Add(cmbImproved);
                    stack.Children.Add(new TextBlock { Text = "Балл ДО:" }); stack.Children.Add(txtBefore);
                    stack.Children.Add(new TextBlock { Text = "Балл ПОСЛЕ:" }); stack.Children.Add(txtAfter);

                    var btn = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                    btn.Click += (s2, a2) =>
                    {
                        if (cmbRehab.SelectedItem == null || cmbScale.SelectedItem == null) { MessageBox.Show("Заполните все поля!"); return; }
                        if (!int.TryParse(txtBefore.Text, out int before)) { MessageBox.Show("Неверный балл ДО!"); return; }
                        if (!int.TryParse(txtAfter.Text, out int after)) { MessageBox.Show("Неверный балл ПОСЛЕ!"); return; }

                        db.Assessments.Add(new Assessment
                        {
                            RehabilitationId = (int)cmbRehab.SelectedValue,
                            ScaleId = (int)cmbScale.SelectedValue,
                            IsImproved = cmbImproved.SelectedValue?.ToString() == "true",
                            ScoreBefore = before,
                            ScoreAfter = after
                        });
                        db.SaveChanges(); LoadScores(); win.Close();
                        MessageBox.Show("Оценка добавлена!");
                    };
                    stack.Children.Add(btn);
                }
                else if (tab == "Пользователи")
                {
                    win.Title = "Добавить пользователя";
                    win.Height = 200;
                    var txtLogin = new TextBox(); var txtPassword = new TextBox();
                    stack.Children.Add(new TextBlock { Text = "Логин:" }); stack.Children.Add(txtLogin);
                    stack.Children.Add(new TextBlock { Text = "Пароль:" }); stack.Children.Add(txtPassword);
                    var btn = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                    btn.Click += (s2, a2) =>
                    {
                        if (!Validate(txtLogin.Text, "Логин")) return;
                        if (!Validate(txtPassword.Text, "Пароль")) return;
                        if (db.Users.Any(u => u.Login == txtLogin.Text)) { MessageBox.Show("Логин уже существует!"); return; }

                        db.Users.Add(new User { Login = txtLogin.Text, Password = txtPassword.Text });
                        db.SaveChanges(); LoadUsers(); win.Close();
                        MessageBox.Show("Пользователь добавлен!");
                    };
                    stack.Children.Add(btn);
                }
                else
                {
                    string[] labels = tab == "Врачи" ? new[] { "Фамилия:", "Имя:", "Отчество:", "Специализация:" } :
                                     tab == "Пациенты" ? new[] { "Фамилия:", "Имя:", "Отчество:", "Год рождения:" } :
                                     tab == "Программы" ? new[] { "Название:", "Количество дней:" } :
                                     new[] { "Название:", "Единица:", "Мин. балл:", "Макс. балл:" };
                    win.Title = $"Добавить {tab}";
                    foreach (var l in labels) { stack.Children.Add(new TextBlock { Text = l }); boxes.Add(new TextBox()); stack.Children.Add(boxes.Last()); }

                    var btn = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                    btn.Click += (s2, a2) =>
                    {
                        try
                        {
                            if (tab == "Врачи")
                            {
                                if (!Validate(boxes[0].Text, "Фамилия")) return;
                                if (!Validate(boxes[1].Text, "Имя")) return;
                                db.Doctors.Add(new Doctor { LastName = boxes[0].Text, FirstName = boxes[1].Text, MiddleName = boxes[2].Text, Specialization = boxes[3].Text });
                                db.SaveChanges(); LoadDoctors();
                            }
                            else if (tab == "Пациенты")
                            {
                                if (!Validate(boxes[0].Text, "Фамилия")) return;
                                if (!Validate(boxes[1].Text, "Имя")) return;
                                if (!Validate(boxes[3].Text, "Год рождения", true, 1900, DateTime.Now.Year)) return;
                                db.Patients.Add(new Patient { LastName = boxes[0].Text, FirstName = boxes[1].Text, MiddleName = boxes[2].Text, BirthYear = int.Parse(boxes[3].Text) });
                                db.SaveChanges(); LoadPatients();
                            }
                            else if (tab == "Программы")
                            {
                                if (!Validate(boxes[0].Text, "Название")) return;
                                if (!Validate(boxes[1].Text, "Количество дней", true, 1, 365)) return;
                                db.Programs.Add(new Program { Name = boxes[0].Text, Days = int.Parse(boxes[1].Text) });
                                db.SaveChanges(); LoadPrograms();
                            }
                            else if (tab == "Шкалы")
                            {
                                if (!Validate(boxes[0].Text, "Название")) return;
                                if (!Validate(boxes[1].Text, "Единица")) return;
                                if (!Validate(boxes[2].Text, "Мин. балл", true, 0, 1000)) return;
                                if (!Validate(boxes[3].Text, "Макс. балл", true, 0, 1000)) return;
                                int min = int.Parse(boxes[2].Text), max = int.Parse(boxes[3].Text);
                                if (min >= max) { MessageBox.Show("Мин. балл должен быть меньше макс. балла!"); return; }
                                db.Scales.Add(new Scale { Name = boxes[0].Text, Unit = boxes[1].Text, MinScore = min, MaxScore = max });
                                db.SaveChanges(); LoadScales();
                            }
                            win.Close();
                            MessageBox.Show("Добавлено!");
                        }
                        catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                    };
                    stack.Children.Add(btn);
                }
                win.Content = stack;
                win.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MainDataGrid.SelectedItem == null) { MessageBox.Show("Выберите запись!"); return; }
                int id = GetSelectedId(MainDataGrid.SelectedItem);
                if (id == 0) { MessageBox.Show("Не удалось получить ID!"); return; }
                string tab = ((TabItem)MainTabControl.SelectedItem).Header.ToString();
                if (MessageBox.Show("Удалить?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

                if (tab == "Врачи") db.Doctors.Remove(db.Doctors.Find(id));
                else if (tab == "Пациенты") db.Patients.Remove(db.Patients.Find(id));
                else if (tab == "Программы") db.Programs.Remove(db.Programs.Find(id));
                else if (tab == "Шкалы") db.Scales.Remove(db.Scales.Find(id));
                else if (tab == "Реабилитации") db.Rehabilitations.Remove(db.Rehabilitations.Find(id));
                else if (tab == "Оценки") db.Assessments.Remove(db.Assessments.Find(id));
                else if (tab == "Пользователи") db.Users.Remove(db.Users.Find(id));
                else { MessageBox.Show("Сводку нельзя удалить"); return; }

                db.SaveChanges();
                if (tab == "Врачи") LoadDoctors();
                else if (tab == "Пациенты") LoadPatients();
                else if (tab == "Программы") LoadPrograms();
                else if (tab == "Шкалы") LoadScales();
                else if (tab == "Реабилитации") LoadRehabilitations();
                else if (tab == "Оценки") LoadScores();
                else if (tab == "Пользователи") LoadUsers();
                MessageBox.Show("Удалено!");
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MainDataGrid.SelectedItem == null) { MessageBox.Show("Выберите запись!"); return; }
                int id = GetSelectedId(MainDataGrid.SelectedItem);
                if (id == 0) { MessageBox.Show("Не удалось получить ID!"); return; }
                string tab = ((TabItem)MainTabControl.SelectedItem).Header.ToString();

                object entity = null;
                if (tab == "Врачи") entity = db.Doctors.Find(id);
                else if (tab == "Пациенты") entity = db.Patients.Find(id);
                else if (tab == "Программы") entity = db.Programs.Find(id);
                else if (tab == "Шкалы") entity = db.Scales.Find(id);
                else if (tab == "Реабилитации") entity = db.Rehabilitations.Find(id);
                else if (tab == "Оценки") entity = db.Assessments.Find(id);
                else if (tab == "Пользователи") entity = db.Users.Find(id);
                else { MessageBox.Show("Сводку нельзя редактировать"); return; }
                if (entity == null) { MessageBox.Show("Запись не найдена!"); return; }

                var win = new Window { Width = 450, Height = 400, Owner = this, WindowStartupLocation = WindowStartupLocation.CenterOwner };
                var stack = new StackPanel { Margin = new Thickness(10) };
                var boxes = new List<TextBox>();

                if (tab == "Врачи" && entity is Doctor d)
                {
                    win.Title = "Редактировать врача";
                    boxes.Add(AddTextBox(stack, "Фамилия:", d.LastName));
                    boxes.Add(AddTextBox(stack, "Имя:", d.FirstName));
                    boxes.Add(AddTextBox(stack, "Отчество:", d.MiddleName));
                    boxes.Add(AddTextBox(stack, "Специализация:", d.Specialization));
                }
                else if (tab == "Пациенты" && entity is Patient p)
                {
                    win.Title = "Редактировать пациента";
                    boxes.Add(AddTextBox(stack, "Фамилия:", p.LastName));
                    boxes.Add(AddTextBox(stack, "Имя:", p.FirstName));
                    boxes.Add(AddTextBox(stack, "Отчество:", p.MiddleName));
                    boxes.Add(AddTextBox(stack, "Год рождения:", p.BirthYear.ToString()));
                }
                else if (tab == "Программы" && entity is Program pr)
                {
                    win.Title = "Редактировать программу";
                    boxes.Add(AddTextBox(stack, "Название:", pr.Name));
                    boxes.Add(AddTextBox(stack, "Количество дней:", pr.Days.ToString()));
                }
                else if (tab == "Шкалы" && entity is Scale sc)
                {
                    win.Title = "Редактировать шкалу";
                    boxes.Add(AddTextBox(stack, "Название:", sc.Name));
                    boxes.Add(AddTextBox(stack, "Единица:", sc.Unit));
                    boxes.Add(AddTextBox(stack, "Мин. балл:", sc.MinScore.ToString()));
                    boxes.Add(AddTextBox(stack, "Макс. балл:", sc.MaxScore.ToString()));
                }
                else if (tab == "Реабилитации" && entity is Rehabilitation r)
                {
                    win.Title = "Редактировать реабилитацию";
                    var cmbPatient = new ComboBox { Height = 30, DisplayMemberPath = "LastName", SelectedValuePath = "Id", ItemsSource = db.Patients.ToList(), SelectedValue = r.PatientId };
                    var cmbDoctor = new ComboBox { Height = 30, DisplayMemberPath = "LastName", SelectedValuePath = "Id", ItemsSource = db.Doctors.ToList(), SelectedValue = r.DoctorId };
                    var cmbProgram = new ComboBox { Height = 30, DisplayMemberPath = "Name", SelectedValuePath = "Id", ItemsSource = db.Programs.ToList(), SelectedValue = r.ProgramId };
                    var txtStart = new TextBox { Text = r.StartDate.ToString("yyyy-MM-dd") };
                    var txtEnd = new TextBox { Text = r.EndDate.ToString("yyyy-MM-dd") };

                    stack.Children.Add(new TextBlock { Text = "Пациент:" }); stack.Children.Add(cmbPatient);
                    stack.Children.Add(new TextBlock { Text = "Врач:" }); stack.Children.Add(cmbDoctor);
                    stack.Children.Add(new TextBlock { Text = "Программа:" }); stack.Children.Add(cmbProgram);
                    stack.Children.Add(new TextBlock { Text = "Дата начала:" }); stack.Children.Add(txtStart);
                    stack.Children.Add(new TextBlock { Text = "Дата окончания:" }); stack.Children.Add(txtEnd);

                    var btn = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                    btn.Click += (s2, a2) =>
                    {
                        if (cmbPatient.SelectedItem == null || cmbDoctor.SelectedItem == null || cmbProgram.SelectedItem == null) { MessageBox.Show("Заполните все поля!"); return; }
                        if (!DateTime.TryParse(txtStart.Text, out DateTime start)) { MessageBox.Show("Неверная дата начала!"); return; }
                        if (!DateTime.TryParse(txtEnd.Text, out DateTime end)) { MessageBox.Show("Неверная дата окончания!"); return; }
                        if (start > end) { MessageBox.Show("Дата начала не может быть позже даты окончания!"); return; }

                        r.PatientId = (int)cmbPatient.SelectedValue;
                        r.DoctorId = (int)cmbDoctor.SelectedValue;
                        r.ProgramId = (int)cmbProgram.SelectedValue;
                        r.StartDate = start; r.EndDate = end;
                        db.SaveChanges(); LoadRehabilitations(); win.Close();
                        MessageBox.Show("Реабилитация обновлена!");
                    };
                    stack.Children.Add(btn);
                    win.Content = stack; win.ShowDialog();
                    return;
                }
                else if (tab == "Оценки" && entity is Assessment a)
                {
                    win.Title = "Редактировать оценку";
                    var cmbRehab = new ComboBox { Height = 30, DisplayMemberPath = "Id", SelectedValuePath = "Id", ItemsSource = db.Rehabilitations.ToList(), SelectedValue = a.RehabilitationId };
                    var cmbScale = new ComboBox { Height = 30, DisplayMemberPath = "Name", SelectedValuePath = "Id", ItemsSource = db.Scales.ToList(), SelectedValue = a.ScaleId };
                    var cmbImproved = new ComboBox { Height = 30 };
                    cmbImproved.Items.Add("true"); cmbImproved.Items.Add("false"); cmbImproved.SelectedItem = a.IsImproved.ToString();
                    var txtBefore = new TextBox { Text = a.ScoreBefore.ToString() };
                    var txtAfter = new TextBox { Text = a.ScoreAfter.ToString() };

                    stack.Children.Add(new TextBlock { Text = "Реабилитация:" }); stack.Children.Add(cmbRehab);
                    stack.Children.Add(new TextBlock { Text = "Шкала:" }); stack.Children.Add(cmbScale);
                    stack.Children.Add(new TextBlock { Text = "Улучшение:" }); stack.Children.Add(cmbImproved);
                    stack.Children.Add(new TextBlock { Text = "Балл ДО:" }); stack.Children.Add(txtBefore);
                    stack.Children.Add(new TextBlock { Text = "Балл ПОСЛЕ:" }); stack.Children.Add(txtAfter);

                    var btn = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                    btn.Click += (s2, a2) =>
                    {
                        if (cmbRehab.SelectedItem == null || cmbScale.SelectedItem == null) { MessageBox.Show("Заполните все поля!"); return; }
                        if (!int.TryParse(txtBefore.Text, out int before)) { MessageBox.Show("Неверный балл ДО!"); return; }
                        if (!int.TryParse(txtAfter.Text, out int after)) { MessageBox.Show("Неверный балл ПОСЛЕ!"); return; }

                        a.RehabilitationId = (int)cmbRehab.SelectedValue;
                        a.ScaleId = (int)cmbScale.SelectedValue;
                        a.IsImproved = cmbImproved.SelectedValue?.ToString() == "true";
                        a.ScoreBefore = before; a.ScoreAfter = after;
                        db.SaveChanges(); LoadScores(); win.Close();
                        MessageBox.Show("Оценка обновлена!");
                    };
                    stack.Children.Add(btn);
                    win.Content = stack; win.ShowDialog();
                    return;
                }
                else if (tab == "Пользователи" && entity is User u)
                {
                    win.Title = "Редактировать пользователя";
                    win.Height = 200;
                    boxes.Add(AddTextBox(stack, "Логин:", u.Login));
                    boxes.Add(AddTextBox(stack, "Пароль:", u.Password));
                }

                var btnSave = new Button { Content = "Сохранить", Background = Brushes.Orange, Height = 30, Margin = new Thickness(0, 20, 0, 0) };
                btnSave.Click += (s2, a2) =>
                {
                    if (tab == "Врачи" && entity is Doctor d1)
                    {
                        if (!Validate(boxes[0].Text, "Фамилия") || !Validate(boxes[1].Text, "Имя")) return;
                        d1.LastName = boxes[0].Text; d1.FirstName = boxes[1].Text; d1.MiddleName = boxes[2].Text; d1.Specialization = boxes[3].Text;
                        db.SaveChanges(); LoadDoctors();
                    }
                    else if (tab == "Пациенты" && entity is Patient p1)
                    {
                        if (!Validate(boxes[0].Text, "Фамилия") || !Validate(boxes[1].Text, "Имя")) return;
                        if (!Validate(boxes[3].Text, "Год рождения", true, 1900, DateTime.Now.Year)) return;
                        p1.LastName = boxes[0].Text; p1.FirstName = boxes[1].Text; p1.MiddleName = boxes[2].Text; p1.BirthYear = int.Parse(boxes[3].Text);
                        db.SaveChanges(); LoadPatients();
                    }
                    else if (tab == "Программы" && entity is Program pr1)
                    {
                        if (!Validate(boxes[0].Text, "Название")) return;
                        if (!Validate(boxes[1].Text, "Количество дней", true, 1, 365)) return;
                        pr1.Name = boxes[0].Text; pr1.Days = int.Parse(boxes[1].Text);
                        db.SaveChanges(); LoadPrograms();
                    }
                    else if (tab == "Шкалы" && entity is Scale sc1)
                    {
                        if (!Validate(boxes[0].Text, "Название")) return;
                        if (!Validate(boxes[1].Text, "Единица")) return;
                        if (!Validate(boxes[2].Text, "Мин. балл", true, 0, 1000)) return;
                        if (!Validate(boxes[3].Text, "Макс. балл", true, 0, 1000)) return;
                        int min = int.Parse(boxes[2].Text), max = int.Parse(boxes[3].Text);
                        if (min >= max) { MessageBox.Show("Мин. балл должен быть меньше макс. балла!"); return; }
                        sc1.Name = boxes[0].Text; sc1.Unit = boxes[1].Text; sc1.MinScore = min; sc1.MaxScore = max;
                        db.SaveChanges(); LoadScales();
                    }
                    else if (tab == "Пользователи" && entity is User u1)
                    {
                        if (!Validate(boxes[0].Text, "Логин")) return;
                        if (!Validate(boxes[1].Text, "Пароль")) return;
                        if (u1.Login != boxes[0].Text && db.Users.Any(u => u.Login == boxes[0].Text)) { MessageBox.Show("Логин уже существует!"); return; }
                        u1.Login = boxes[0].Text; u1.Password = boxes[1].Text;
                        db.SaveChanges(); LoadUsers();
                    }
                    win.Close();
                    MessageBox.Show("Обновлено!");
                };
                stack.Children.Add(btnSave);
                win.Content = stack;
                win.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private TextBox AddTextBox(StackPanel stack, string label, string defaultValue)
        {
            stack.Children.Add(new TextBlock { Text = label });
            var tb = new TextBox { Text = defaultValue };
            stack.Children.Add(tb);
            return tb;
        }

        private int GetSelectedId(object selected)
        {
            var idProperty = selected.GetType().GetProperty("Id");
            return idProperty != null ? (int)idProperty.GetValue(selected) : 0;
        }
    }
}