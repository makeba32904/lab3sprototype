using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;

namespace SocialAPP.UI
{
    public class PostControl : Control
    {
        private string _username = "User";
        private Image? _postImage = null;
        private int _likes = 0;
        private string _selectedReaction = "";
        private Dictionary<string, int> _reactionCounts = new Dictionary<string, int>();

        private const int ReactionY = 270;
        private const int ReactionSize = 30;
        private int hoveredReactionIndex = -1;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? PostImage
        {
            get => _postImage;
            set { _postImage = value; Invalidate(); }
        }

        [DefaultValue("User")]
        public string Username
        {
            get => _username;
            set { _username = value; Invalidate(); }
        }

        [DefaultValue(0)]
        public int Likes
        {
            get => _likes;
            set { _likes = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> Reactions { get; set; } = new List<string> { "❤️", "😂", "😮", "😢", "😡", "👍" };

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedReaction
        {
            get => _selectedReaction;
            private set
            {
                _selectedReaction = value;
                Invalidate();
            }
        }

        public event EventHandler? PostLiked;
        public event EventHandler? ReactionSelected;

        public PostControl()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(250, 330);
            foreach (var reaction in Reactions)
            {
                _reactionCounts[reaction] = 0;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            g.FillRectangle(Brushes.White, 0, 0, Width, Height);

            g.DrawString(Username, Font, Brushes.Black, 10, 10);

            if (PostImage != null)
                g.DrawImage(PostImage, 10, 35, 230, 185);

            string likeLabel = string.IsNullOrEmpty(SelectedReaction)
                ? $"❤️ {Likes}"
                : $"{SelectedReaction} {Likes}";
            int a = 10;

            using (var emojiFont = new Font("Segoe UI Emoji", 12))
            {
                var topReactions = GetTopReactions();
                foreach (var reaction in topReactions)
                {
                    g.DrawString(reaction, emojiFont, Brushes.Black, a, 230);
                    a += 20;
                }
            }

            g.DrawString($"{Likes}", Font, Brushes.Black, a + 5, 230);

            using (var emojiFont = new Font("Segoe UI Emoji", 14))
            {
                int x = 10;

                for (int i = 0; i < Reactions.Count; i++)
                {
                    Rectangle rect = new Rectangle(x, ReactionY, ReactionSize, ReactionSize);

                    if (i == hoveredReactionIndex)
                    {
                        g.FillEllipse(Brushes.LightGray, rect);
                    }

                    if (Reactions[i] == SelectedReaction)
                    {
                        GraphicsPath path = new GraphicsPath();
                        path.AddEllipse(rect);
                        g.FillPath(Brushes.LightBlue, path);
                    }

                    g.DrawString(Reactions[i], emojiFont, Brushes.Black, x, ReactionY);

                    x += ReactionSize;
                }
            }

            g.DrawRectangle(Pens.Gray, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            // Like zone (above reaction row)
            if (e.Y >= 220 && e.Y < ReactionY)
            {
                Likes++;
                PostLiked?.Invoke(this, EventArgs.Empty);
                Invalidate();
                return;
            }

            // Reaction zone
            if (e.Y >= ReactionY && e.Y <= ReactionY + ReactionSize)
            {
                for (int i = 0; i < Reactions.Count; i++)
                {
                    Rectangle rect = new Rectangle(10 + i * ReactionSize, ReactionY, ReactionSize, ReactionSize);

                    if (rect.Contains(e.Location))
                    {
                        string reaction = Reactions[i];

                        SelectedReaction = reaction;
                        _reactionCounts[reaction]++;
                        Likes++;

                        ReactionSelected?.Invoke(this, EventArgs.Empty);
                        Invalidate();
                        return;
                    }
                }
            }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            hoveredReactionIndex = -1;

            for (int i = 0; i < Reactions.Count; i++)
            {
                Rectangle rect = new Rectangle(10 + i * ReactionSize, ReactionY, ReactionSize, ReactionSize);

                if (rect.Contains(e.Location))
                {
                    hoveredReactionIndex = i;
                    Cursor = Cursors.Hand;
                    Invalidate();
                    return;
                }
            }

            Cursor = Cursors.Default;
            Invalidate();
        }
        private List<string> GetTopReactions()
        {
            return _reactionCounts
                .Where(r => r.Value > 0)
                .OrderByDescending(r => r.Value)
                .Take(3)
                .Select(r => r.Key)
                .ToList();
        }
    }
}