using WinFormsOfTask1;
using WinFormsOfTask2;
using WinFormsOfTask3;
using WinFormsOfTask4;
using WinFormsOfTask5;
using WinFormsOfTask6;

namespace Lab6InWinForms;

public partial class MenuForm : Form
{
    public MenuForm()
        => InitializeComponent();

    private void FirstTaskButtonClicked(object sender, EventArgs e)
        => new FormOf1().ShowDialog();

    private void SecondButtonTaskClicked(object sender, EventArgs e)
        => new FormOf2().ShowDialog();

    private void ThirdButtonTaskClicked(object sender, EventArgs e)
        => new FormOf3().ShowDialog();

    private void FourhTaskButtonClicked(object sender, EventArgs e)
        => new FormOf4().ShowDialog();

    private void FifthTaskButtonClicked(object sender, EventArgs e)
        => new FormOf5().ShowDialog();

    private void SixthTaskButtonClicked(object sender, EventArgs e)
        => new FormOf6().ShowDialog();
}
