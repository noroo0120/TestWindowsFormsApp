using System;
using System.Windows.Forms;

namespace TestWindowsFormsApp
{
    public class VideoForm : Form
    {
        TextBox tCode, tCategory, tTitle, tmainactor, tdirector, tPublisher;
        DateTimePicker dpPublish;
        Label lblCount;
        DataGridView grid;

        public VideoForm()
        {
            Text = "비디오 정보"; Width = 720; Height = 600;

            UI.Lbl(this, "비디오 코드", 20, 20); tCode = UI.Txt(this, 110, 20);
            UI.Lbl(this, "분류", 290, 20); tCategory = UI.Txt(this, 360, 20);
            UI.Lbl(this, "제목", 20, 55); tTitle = UI.Txt(this, 110, 55, 400);
            UI.Lbl(this, "주연 배우", 20, 90); tmainactor = UI.Txt(this, 110, 90);
            UI.Lbl(this, "감독", 290, 90); tdirector = UI.Txt(this, 360, 90);
            UI.Lbl(this, "제작 및 배급사", 20, 125); tPublisher = UI.Txt(this, 110, 125);
            UI.Lbl(this, "출시일", 290, 125);
            dpPublish = new DateTimePicker { Left = 360, Top = 125, Width = 150, Format = DateTimePickerFormat.Short };
            Controls.Add(dpPublish);

            UI.Btn(this, "추가", 20, 165, (s, e) => NewMode());
            UI.Btn(this, "저장", 110, 165, (s, e) => Save());
            UI.Btn(this, "삭제", 200, 165, (s, e) => Delete());
            UI.Btn(this, "취소", 290, 165, (s, e) => Load());
            UI.Btn(this, "나가기", 540, 165, (s, e) => Close());

            UI.Lbl(this, "전체 비디오 수 :", 20, 205, 110);
            lblCount = new Label { Left = 135, Top = 209, Width = 80, Text = "0권" };
            Controls.Add(lblCount);

            grid = new DataGridView
            {
                Left = 20,
                Top = 235,
                Width = 660,
                Height = 320,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.CellClick += (s, e) => { if (e.RowIndex >= 0) LoadRow(e.RowIndex); };
            Controls.Add(grid);

            Load();
        }

        void Load()
        {
            grid.DataSource = Videodao.GetAll();
            lblCount.Text = Videodao.Count() + "권";
        }

        void NewMode()
        {
            tCode.Text = tCategory.Text = tTitle.Text = tmainactor.Text =
                tdirector.Text = tPublisher.Text = "";
            dpPublish.Value = DateTime.Today;
            tCode.Focus();
        }

        // 그리드 한 줄 클릭 → 입력칸에 채우기
        void LoadRow(int row)
        {
            string code = grid.Rows[row].Cells["코드"].Value.ToString();
            var b = Videodao.GetByCode(code);
            if (b == null) return;
            tCode.Text = b.VideoCode; tCategory.Text = b.Category; tTitle.Text = b.Title;
            tmainactor.Text = b.mainactor; tdirector.Text = b.director; tPublisher.Text = b.Publisher;
            dpPublish.Value = b.PublishDate;
        }

        // 코드가 있으면 UPDATE, 없으면 INSERT (저장 버튼 하나로 처리)
        void Save()
        {
            if (tCode.Text.Trim() == "")
            { MessageBox.Show("비디오 코드를 입력하세요."); return; }

            var b = new Video
            {
                VideoCode = tCode.Text.Trim(),
                Category = tCategory.Text.Trim(),
                Title = tTitle.Text.Trim(),
                mainactor = tmainactor.Text.Trim(),
                director = tdirector.Text.Trim(),
                Publisher = tPublisher.Text.Trim(),
                PublishDate = dpPublish.Value.Date
            };
            try
            {
                if (Videodao.Exists(b.VideoCode)) Videodao.Update(b);
                else Videodao.Insert(b);
                Load();
                MessageBox.Show("저장되었습니다.");
            }
            catch (Exception ex) { MessageBox.Show("오류: " + ex.Message); }
        }

        void Delete()
        {
            if (tCode.Text.Trim() == "") return;
            if (MessageBox.Show("삭제하시겠습니까?", "확인", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { Videodao.Delete(tCode.Text.Trim()); Load(); NewMode(); }
            catch (Exception ex) { MessageBox.Show("대여 이력이 있으면 삭제 불가.\n" + ex.Message); }
        }
    }
}