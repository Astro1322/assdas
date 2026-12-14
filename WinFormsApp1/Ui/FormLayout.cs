using System.Drawing;
using System.Windows.Forms;

namespace GAI.Ui;

/// <summary>
/// Единая раскладка полей в табличных формах: подпись над полем,
/// две равные колонки. Используется во всех карточках редактирования,
/// чтобы поля не «съезжали» вправо относительно широких полей.
/// </summary>
public static class FormLayout
{
    /// <summary>Пара полей в двух колонках: подпись сверху, поле снизу.</summary>
    public static void Pair(TableLayoutPanel table, ref int row, string caption1, Control control1,
        string caption2, Control control2)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

        var label1 = Ui.FieldLabel(caption1);
        label1.AutoSize = false;
        label1.Dock = DockStyle.Fill;
        label1.TextAlign = ContentAlignment.MiddleLeft;
        label1.Margin = new Padding(0, 0, 8, 0);
        table.Controls.Add(label1, 0, row);

        var label2 = Ui.FieldLabel(caption2);
        label2.AutoSize = false;
        label2.Dock = DockStyle.Fill;
        label2.TextAlign = ContentAlignment.MiddleLeft;
        label2.Margin = new Padding(12, 0, 0, 0);
        table.Controls.Add(label2, 1, row);
        row++;

        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        control1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control1.Margin = new Padding(0, 4, 8, 6);
        table.Controls.Add(control1, 0, row);

        control2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control2.Margin = new Padding(12, 4, 0, 6);
        table.Controls.Add(control2, 1, row);
        row++;
    }

    /// <summary>Поле на всю ширину формы.</summary>
    public static void Wide(TableLayoutPanel table, ref int row, string caption, Control control,
        int controlHeight = 30, int rowHeight = 0)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

        var label = Ui.FieldLabel(caption);
        label.AutoSize = false;
        label.Margin = new Padding(0);
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleLeft;
        table.Controls.Add(label, 0, row);
        table.SetColumnSpan(label, 2);
        row++;

        table.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight > 0 ? rowHeight : controlHeight + 12));
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(0, 4, 0, 6);
        control.Height = controlHeight;
        table.Controls.Add(control, 0, row);
        table.SetColumnSpan(control, 2);
        row++;
    }
}
