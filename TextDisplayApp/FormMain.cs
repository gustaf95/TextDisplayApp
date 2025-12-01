using System;
using System.Drawing;
using System.Windows.Forms;

namespace TextDisplayApp
{
    public partial class FormMain : Form
    {
        private Color _textColor = Color.White;      // 현재 선택된 텍스트 색
        private DisplayForm _displayForm;            // 표시용 창
        private Font _selectedFont = new Font("맑은 고딕", 48, FontStyle.Bold);

        public FormMain()
        {
            InitializeComponent();
        }

        // 폼 로드 시 초기 설정
        private void Form1_Load(object sender, EventArgs e)
        {
            // ===== 1) 기존 UI 초기 설정 =====

            // 정렬 옵션
            cmbAlign.Items.Add("왼쪽");
            cmbAlign.Items.Add("가운데");
            cmbAlign.Items.Add("오른쪽");
            cmbAlign.SelectedIndex = 1; // 기본값: 가운데

            // 폰트 크기 설정
            numFontSize.Minimum = 10;
            numFontSize.Maximum = 200;
            numFontSize.Value = 48;

            // X, Y 위치%
            numX.Minimum = 0;
            numX.Maximum = 100;
            numY.Minimum = 0;
            numY.Maximum = 100;
            numX.Value = 50;
            numY.Value = 50;

            // 모니터 목록
            var screens = Screen.AllScreens;
            for (int i = 0; i < screens.Length; i++)
            {
                cmbMonitor.Items.Add(
                    $"{i + 1}번 모니터 ({screens[i].Bounds.Width}x{screens[i].Bounds.Height})"
                );
            }

            if (cmbMonitor.Items.Count > 0)
                cmbMonitor.SelectedIndex = 0;

            // ===== 2) 저장돼 있던 값 불러오기 =====
            var s = Properties.Settings.Default;

            // 텍스트
            txtContent.Text = s.TextContent ?? "";

            // 폰트 크기
            if (s.FontSize >= (int)numFontSize.Minimum && s.FontSize <= (int)numFontSize.Maximum)
                numFontSize.Value = s.FontSize;

            // 글자 색
            if (s.TextColorArgb != -1)
            {
                _textColor = Color.FromArgb(s.TextColorArgb);
                btnColor.BackColor = _textColor;
            }

            // 정렬
            if (s.AlignIndex >= 0 && s.AlignIndex < cmbAlign.Items.Count)
                cmbAlign.SelectedIndex = s.AlignIndex;

            // 모니터 인덱스
            if (s.MonitorIndex >= 0 && s.MonitorIndex < cmbMonitor.Items.Count)
                cmbMonitor.SelectedIndex = s.MonitorIndex;

            // 위치 X, Y
            if (s.PosXPercent >= numX.Minimum && s.PosXPercent <= numX.Maximum)
                numX.Value = s.PosXPercent;

            if (s.PosYPercent >= numY.Minimum && s.PosYPercent <= numY.Maximum)
                numY.Value = s.PosYPercent;

            // ===== 폰트 복원 =====
            string fontName = string.IsNullOrEmpty(s.FontName) ? "맑은 고딕" : s.FontName;
            float fontSize = (float)numFontSize.Value;           // 위에서 복원한 값 사용
            FontStyle style = FontStyle.Bold;

            if (s.FontStyle >= 0)
            {
                try { style = (FontStyle)s.FontStyle; }
                catch { style = FontStyle.Bold; }
            }

            try
            {
                _selectedFont = new Font(fontName, fontSize, style);
            }
            catch
            {
                // 혹시 폰트가 설치 안 되어 있으면 기본값으로
                _selectedFont = new Font("맑은 고딕", fontSize, style);
            }
        }


        // 색 선택 버튼
        private void btnColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.Color = _textColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _textColor = dlg.Color;
                    btnColor.BackColor = _textColor;
                }
            }
        }

        // 정렬 문자열 → ContentAlignment
        private ContentAlignment GetAlignment()
        {
            switch (cmbAlign.SelectedItem?.ToString())
            {
                case "왼쪽":
                    return ContentAlignment.MiddleLeft;
                case "오른쪽":
                    return ContentAlignment.MiddleRight;
                default:
                    return ContentAlignment.MiddleCenter;
            }
        }

        // "표시하기" 버튼
        private void btnShow_Click(object sender, EventArgs e)
        {
            // 이미 DisplayForm이 떠 있는 경우 → 닫고 종료 (토글 OFF)
            if (_displayForm != null && !_displayForm.IsDisposed)
            {
                _displayForm.Close();
                _displayForm = null;
                return;
            }

            // DisplayForm이 없는 경우 → 새로 생성 (토글 ON)
            if (cmbMonitor.SelectedIndex < 0)
            {
                MessageBox.Show("모니터를 선택하세요.");
                return;
            }

            var screens = Screen.AllScreens;
            var screen = screens[cmbMonitor.SelectedIndex];

            string text = txtContent.Text;
            float fontSize = (float)numFontSize.Value;
            float xPercent = (float)numX.Value;
            float yPercent = (float)numY.Value;
            var align = GetAlignment();

            _displayForm = new DisplayForm(
                text,
                _textColor,
                fontSize,
                align,
                screen,
                xPercent,
                yPercent,
                _selectedFont
            );

            _displayForm.Show();
        }


        // 예전에 디자이너가 연결해 둔 이벤트들 (안 써도 되지만 남겨둠)
        private void label1_Click(object sender, EventArgs e)
        {
            // 아무 작업 안 함
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            // 아무 작업 안 함
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // 아무 작업 안 함
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            var s = Properties.Settings.Default;

            s.TextContent = txtContent.Text;

            // 폰트 정보 저장
            s.FontName = _selectedFont.Name;
            s.FontSize = (int)_selectedFont.Size;
            s.FontStyle = (int)_selectedFont.Style;

            s.TextColorArgb = _textColor.ToArgb();
            s.AlignIndex = cmbAlign.SelectedIndex;
            s.MonitorIndex = cmbMonitor.SelectedIndex;
            s.PosXPercent = (int)numX.Value;
            s.PosYPercent = (int)numY.Value;

            s.Save();
        }


        private void btnFont_Click(object sender, EventArgs e)
        {
            using (FontDialog dlg = new FontDialog())
            {
                dlg.Font = _selectedFont;
                dlg.ShowColor = false;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _selectedFont = dlg.Font;

                    // 폰트 크기 NumericUpDown에도 반영
                    if (dlg.Font.Size >= (float)numFontSize.Minimum &&
                        dlg.Font.Size <= (float)numFontSize.Maximum)
                    {
                        numFontSize.Value = (decimal)dlg.Font.Size;
                    }
                }
            }
        }

    }
}
