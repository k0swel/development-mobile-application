namespace App.Controls;

public partial class BtnLookup : ImageButton
{
	public BtnLookup()
	{
		InitializeComponent();
	}

	public void Disable() {
		this.IsEnabled = false;
	}
	public void Enable() {
		this.IsEnabled = true;
	}
}