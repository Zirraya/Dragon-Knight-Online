using DragonKnightServer.Database;
using System.Drawing;
using System.Windows.Forms;

namespace DragonKnightAdminPanel;

internal sealed class AdminForm : Form
{
    private readonly TextBox nameBox = new();
    private readonly NumericUpDown levelBox = new();
    private readonly NumericUpDown speedBox = new();
    private readonly ComboBox dragonBox = new();
    private readonly Label statusLabel = new();

    private static readonly (ushort Id, string Name)[] DragonContracts =
    [
        (41018, "Молодой — красный"), (41019, "Молодой — белый"),
        (41020, "Молодой — синий"), (41021, "Молодой — чёрный"),
        (41022, "Молодой — бронзовый"), (41023, "Молодой — серебряный"),
        (41024, "Молодой — золотой"),
        (41511, "Союз — серебряный"), (41512, "Союз — белый"),
        (41513, "Союз — золотой"), (41514, "Союз — красный"),
        (41515, "Союз — синий"), (41516, "Союз — чёрный"),
        (41517, "Союз — бронзовый")
    ];

    public AdminForm()
    {
        Text = "Dragon Knight — админ-панель";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(560, 390);
        Size = new Size(620, 440);
        Font = new Font("Segoe UI", 10F);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 6 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < root.RowCount; i++)
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 0 ? 52 : 50));
        Controls.Add(root);

        var title = new Label { Text = "Администрирование персонажа", Dock = DockStyle.Fill, AutoSize = false, Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        root.Controls.Add(title, 0, 0);
        root.SetColumnSpan(title, 2);

        AddRow(root, 1, "Имя персонажа", nameBox);
        levelBox.Minimum = 1; levelBox.Maximum = 90; levelBox.Value = 1;
        AddRow(root, 2, "Уровень", levelBox);
        speedBox.Minimum = 100; speedBox.Maximum = 10000; speedBox.Value = 700; speedBox.Increment = 50;
        AddRow(root, 3, "Скорость", speedBox);

        foreach (var dragon in DragonContracts)
            dragonBox.Items.Add(new DragonChoice(dragon.Id, dragon.Name));
        dragonBox.DropDownStyle = ComboBoxStyle.DropDownList;
        dragonBox.SelectedIndex = 0;
        AddRow(root, 4, "Камень дракона", dragonBox);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        actions.Controls.Add(Button("Изменить уровень", (_, _) => ShowResult(AdminRepository.SetLevel(nameBox.Text, (int)levelBox.Value))));
        actions.Controls.Add(Button("Изменить скорость", (_, _) => ShowResult(AdminRepository.SetSpeed(nameBox.Text, (int)speedBox.Value))));
        actions.Controls.Add(Button("Выдать дракона", (_, _) =>
        {
            if (dragonBox.SelectedItem is DragonChoice dragon)
                ShowResult(AdminRepository.GrantAdultDragon(nameBox.Text, dragon.Id));
        }));
        root.Controls.Add(actions, 0, 5);
        root.SetColumnSpan(actions, 2);

        statusLabel.Text = "Готово. Сервер и игру запускать не требуется.";
        statusLabel.Dock = DockStyle.Bottom;
        statusLabel.Padding = new Padding(22, 0, 22, 14);
        statusLabel.ForeColor = Color.DimGray;
        Controls.Add(statusLabel);
    }

    private static void AddRow(TableLayoutPanel root, int row, string labelText, Control control)
    {
        root.Controls.Add(new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        control.Dock = DockStyle.Fill;
        root.Controls.Add(control, 1, row);
    }

    private static Button Button(string text, EventHandler click)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(10, 5, 10, 5) };
        button.Click += click;
        return button;
    }

    private void ShowResult(AdminOperationResult result)
    {
        statusLabel.Text = result.Message;
        statusLabel.ForeColor = result.Succeeded ? Color.DarkGreen : Color.Firebrick;
    }

    private sealed record DragonChoice(ushort Id, string Name)
    {
        public override string ToString() => Name;
    }
}
