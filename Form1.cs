namespace NotePadApp;

public partial class Form1 : Form
{
    private RichTextBox noteBox;
    public Form1()
    {
        InitializeComponent();

        this.Text = "My Notes App";

        noteBox = new RichTextBox();
        noteBox.Size = new System.Drawing.Size(400,200);
        noteBox.Location = new System.Drawing.Point(50,50);

        this.Controls.Add(noteBox);
    }
}
