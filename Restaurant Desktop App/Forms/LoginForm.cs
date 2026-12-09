namespace RestaurantDesktopApp.Forms;

public class LoginForm : Form
{
    private readonly TextBox _usernameBox = new();
    private readonly TextBox _passwordBox = new();

    public string Username => _usernameBox.Text.Trim();
    public string Password => _passwordBox.Text;

    public LoginForm()
    {
        Text = "Administrator Login";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(370, 255);
        BackColor = Color.White;

        Label heading = new()
        {
            Text = "ADMINISTRATOR LOGIN",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 50, 78),
            AutoSize = true,
            Location = new Point(25, 20)
        };
        Controls.Add(heading);

        AddField("Username", _usernameBox, 75);
        AddField("Password", _passwordBox, 130);
        _passwordBox.UseSystemPasswordChar = true;

        Button loginButton = new()
        {
            Text = "Login",
            Location = new Point(25, 190),
            Size = new Size(145, 38),
            BackColor = Color.FromArgb(35, 105, 170),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        loginButton.Click += LoginButton_Click;
        Controls.Add(loginButton);

        Button cancelButton = new()
        {
            Text = "Cancel",
            Location = new Point(185, 190),
            Size = new Size(145, 38),
            DialogResult = DialogResult.Cancel
        };
        Controls.Add(cancelButton);
        AcceptButton = loginButton;
        CancelButton = cancelButton;
    }

    private void AddField(string labelText, TextBox textBox, int top)
    {
        Label label = new() { Text = labelText, Location = new Point(25, top), AutoSize = true };
        textBox.Location = new Point(115, top - 4);
        textBox.Size = new Size(215, 28);
        Controls.Add(label);
        Controls.Add(textBox);
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            MessageBox.Show("Enter both username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
