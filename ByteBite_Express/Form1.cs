namespace ByteBite_Express
{
    public partial class Form1 : Form
    {
        private readonly TouchTriggerButton[] categoryButtons;
        private readonly LeftTabClientScript leftTabClientScript = new LeftTabClientScript();
        private readonly MiddleTabClientScript middleTabScript = new MiddleTabClientScript();
        public Form1()
        {
            InitializeComponent();
            categoryButtons = new[] { categoryBtn1, categoryBtn2, categoryBtn3, categoryBtn4, categoryBtn5, categoryBtn6 };
            leftTabClientScript.Run(categoryButtons);
            middleTabScript.Run(MenuGrid, CategoryDisplayLabel, categoryButtons);
            AppState.SelectedCategoryChanged += AppState.ClearSelectedItem;
        }

        private void SwitchWindow_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }
    }
}
