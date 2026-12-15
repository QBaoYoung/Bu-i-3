namespace Demo_Bất_đồng_bộ_và_Đồng_bộ
{
    public partial class Form1 : Form
    {
        private int _soLanClick = 0;
        private bool _dangCho = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnDongBo_Click_Click(object sender, EventArgs e)
        {
            _soLanClick = 0;
            _dangCho = true;
            lblTrangThai.Text = "Đang tải   Đồng Bộ  ...";
            lblTrangThai.Refresh();

            Thread.Sleep(5000);
            lblTrangThai.Text = "Đã tải xong dữ liệu";
        }

        private async void btnBatDongBo_Click_Click(object sender, EventArgs e)
        {
            _soLanClick = 0;
            _dangCho = true;
            lblTrangThai.Text = "Đang tải   Bất Đồng Bộ  ...";

            await Task.Delay(5000);

            lblTrangThai.Text = "Đã tải xong dữ liệu";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(_dangCho)    

           {
                _soLanClick++;   
                lblDem.Text = $"Số lần bấm nút 'Click thử' trong lúc chờ: {_soLanClick}";

                
            }
        }
    }
}
