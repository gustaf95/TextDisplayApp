using System;
using System.Drawing;
using System.Windows.Forms;

namespace TextDisplayApp
{
    public partial class DisplayForm : Form
    {
        private readonly string _text;
        private readonly Color _color;
        private readonly float _fontSize;
        private readonly ContentAlignment _alignment;
        private readonly Screen _screen;
        private readonly float _xPercent;
        private readonly float _yPercent;
        private readonly Font _font;

        public DisplayForm(
            string text,
            Color color,
            float fontSize,
            ContentAlignment alignment,
            Screen screen,
            float xPercent,
            float yPercent,
            Font font)
        {
            InitializeComponent();

            _text = text;
            _color = color;
            _fontSize = fontSize;
            _alignment = alignment;
            _screen = screen;
            _xPercent = xPercent;
            _yPercent = yPercent;
            _font = font;
        }

        private void DisplayForm_Load(object sender, EventArgs e)
        {
            // 폼을 해당 모니터 전체 화면으로 위치시키기
            this.StartPosition = FormStartPosition.Manual;
            this.Location = _screen.Bounds.Location;
            this.Size = _screen.Bounds.Size;

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;

            // ▼ 배경 투명 처리용 (잘 안 쓰는 색을 하나 선택)
            //　this.BackColor = Color.Lime;
            //　this.TransparencyKey = Color.Lime;
            // ▲ 이 두 줄이 핵심

            // 텍스트 설정
            lblText.Text = _text;
            lblText.ForeColor = _color;
            lblText.Font = _font;
            lblText.TextAlign = _alignment;
            lblText.AutoSize = true;

            // 위치(%) → 실제 좌표로 (Y는 그대로 사용)
            int targetX = (int)(_screen.Bounds.Width * (_xPercent / 100.0f));
            int targetY = (int)(_screen.Bounds.Height * (_yPercent / 100.0f));

            // 정렬에 따라 X 위치 계산
            int labelX;
            switch (_alignment)
            {
                case ContentAlignment.MiddleLeft:
                    // 화면 왼쪽에 붙이기 (여백 조금)
                    labelX = 10;
                    break;

                case ContentAlignment.MiddleRight:
                    // 화면 오른쪽에 붙이기 (여백 조금)
                    labelX = _screen.Bounds.Width - lblText.Width - 10;
                    break;

                case ContentAlignment.MiddleCenter:
                default:
                    // 가운데 정렬: 기존 방식처럼 중심 기준
                    labelX = targetX - lblText.Width / 2;
                    break;
            }

            // Y 위치는 가운데 기준으로
            int labelY = targetY - lblText.Height / 2;

            // 최종 위치 적용
            lblText.Location = new Point(labelX, labelY);

        }


        // ESC 키로 창 닫기
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
