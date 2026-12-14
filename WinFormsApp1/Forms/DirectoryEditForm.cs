using GAI.Services;
using GAI.Ui;

namespace GAI.Forms;

public partial class DirectoryEditForm : Form
{
    public string Code => txtCode.Text.Trim();
    public string NameValue => txtName.Text.Trim();
    public string Address => txtAddress.Text.Trim();
    public string Phone => txtPhone.Text.Trim();
    public int ParentId => cboParent.SelectedItem is LookupItem item ? item.Id : 0;

    public DirectoryEditForm(string title, string nameCaption = "Наименование *")
    {
        InitializeComponent();
        Ui.Ui.PlaceDialogButtons(this, btnOk, btnCancel);
        Text = title;
        lblTitle.Text = title;
        lblName.Text = nameCaption;
        lblCode.Visible = txtCode.Visible = false;
        lblParent.Visible = cboParent.Visible = false;
        lblAddress.Visible = txtAddress.Visible = false;
        lblPhone.Visible = txtPhone.Visible = false;
        Relayout();
        btnOk.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                Ui.Ui.Warning("Укажите наименование.");
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    private bool _showCode;
    private bool _showParent;
    private bool _showAddress;
    private bool _showPhone;

    public DirectoryEditForm SetCode(string value, bool visible = true)
    {
        txtCode.Text = value;
        _showCode = visible;
        lblCode.Visible = txtCode.Visible = visible;
        Relayout();
        return this;
    }

    public DirectoryEditForm SetName(string value)
    {
        txtName.Text = value;
        return this;
    }

    public DirectoryEditForm SetParent(IEnumerable<LookupItem> items, int? selectedId, string caption = "Родительская запись")
    {
        lblParent.Text = caption;
        if (items != null) Ui.Ui.Bind(cboParent, items, selectedId);
        _showParent = items != null;
        lblParent.Visible = cboParent.Visible = items != null;
        Relayout();
        return this;
    }

    public DirectoryEditForm SetAddress(string value, bool visible)
    {
        _showAddress = visible;
        lblAddress.Visible = txtAddress.Visible = visible;
        txtAddress.Text = value;
        Relayout();
        return this;
    }

    public DirectoryEditForm SetPhone(string value, bool visible)
    {
        _showPhone = visible;
        lblPhone.Visible = txtPhone.Visible = visible;
        txtPhone.Text = value;
        Relayout();
        return this;
    }

    /// <summary>Складывает видимые поля без пустых промежутков и подгоняет высоту окна.</summary>
    private void Relayout()
    {
        var rows = new (Label Label, Control Field, bool Shown)[]
        {
            (lblCode, txtCode, _showCode),
            (lblName, txtName, true),
            (lblParent, cboParent, _showParent),
            (lblAddress, txtAddress, _showAddress),
            (lblPhone, txtPhone, _showPhone)
        };

        var y = 66;
        foreach (var (label, field, shown) in rows)
        {
            if (!shown) continue;
            label.Location = new Point(24, y);
            field.Location = new Point(24, y + 20);
            y += 60;
        }

        var height = Math.Max(200, y + 62);
        if (ClientSize.Height != height) ClientSize = new Size(480, height);
    }
}
