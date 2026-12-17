namespace Toli
{
    // "Програмын тухай" цонх
    public class AboutForm : Form
    {
        // ↓↓↓ Өөрийн нэр, оюутны кодоо энд бичнэ ↓↓↓
        public const string StudentName = "Зейнеп";
        public const string StudentCode = "M.SW24D029";

        private const string AboutText =
            "Монгол:\r\n" +
            "Энэхүү толь бичиг нь англи, орос, монгол гурван хэлний үгсийг хадгалж, " +
            "хайх, нэмэх, засах, устгах боломжтой. Үгсийг SQLite өгөгдлийн санд хадгална.\r\n\r\n" +
            "English:\r\n" +
            "This dictionary stores words in English, Russian and Mongolian. " +
            "You can search, add, edit and delete words. Data is saved in an SQLite database.\r\n\r\n" +
            "Русский:\r\n" +
            "Этот словарь хранит слова на английском, русском и монгольском языках. " +
            "Можно искать, добавлять, изменять и удалять слова. Данные хранятся в базе данных SQLite.";

        public AboutForm()
        {
            Text = "Програмын тухай";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 400);
            Font = new Font("Segoe UI", 9.5F);

            var lblTitle = new Label
            {
                Text = "Гурван хэлний толь бичиг",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            var lblAuthor = new Label
            {
                Text = $"Хийсэн: {StudentName}\r\nОюутны код: {StudentCode}",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(22, 56)
            };

            var txtAbout = new TextBox
            {
                Text = AboutText,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = SystemColors.Window,
                Location = new Point(22, 110),
                Size = new Size(416, 230),
                TabStop = false
            };

            var btnOk = new Button
            {
                Text = "Хаах",
                DialogResult = DialogResult.OK,
                Size = new Size(90, 30),
                Location = new Point(348, 355)
            };

            Controls.AddRange(new Control[] { lblTitle, lblAuthor, txtAbout, btnOk });
            AcceptButton = btnOk;
            CancelButton = btnOk;
        }
    }
}
