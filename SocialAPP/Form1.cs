using SocialAPP.UI;

namespace SocialAPP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeFeed();
        }

        private void InitializeFeed()
        {
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;
            panel.FlowDirection = FlowDirection.TopDown;
            panel.WrapContents = false;
            panel.Padding = new Padding(10);
            panel.BackColor = Color.FromArgb(240, 242, 245);

            this.Controls.Add(panel);

            for (int i = 0; i < 5; i++)
            {
                PostControl post = new PostControl();
                post.Width = 350;
                post.Height = 400;
                post.Username = $"User {i + 1}";
                post.PostImage = Image.FromFile("sample.jpg");
                post.Margin = new Padding(10);

                post.PostLiked += (s, e) =>
                {
                    MessageBox.Show($"{post.Username} post liked!");
                };

                panel.Controls.Add(post);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void postControl1_Click(object sender, EventArgs e)
        {

        }
    }
}