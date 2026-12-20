using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyTheme(); // 程式啟動時自動套用奶茶文青風美化
        }

        // --- 自動美化介面（不用自己慢慢改屬性） ---
        private void ApplyTheme()
        {
            // 1. 視窗整體底色、字體、鎖定最大化
            this.BackColor = Color.FromArgb(253, 248, 242); // 牛奶燕麥色
            this.Font = new Font("微軟正黑體", 10.5F, FontStyle.Regular);
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen; // 執行時自動出現在螢幕正中間

            // 2. 美化 4 個群組框與裡面的選項
            GroupBox[] groups = { groupBox1, groupBox2, groupBox3, groupBox4 };
            foreach (GroupBox g in groups)
            {
                g.ForeColor = Color.FromArgb(120, 75, 45); // 深焦糖色標題
                g.Font = new Font("微軟正黑體", 11F, FontStyle.Bold);

                foreach (Control c in g.Controls)
                {
                    if (c is RadioButton || c is CheckBox)
                    {
                        c.ForeColor = Color.FromArgb(60, 45, 35); // 深咖啡色選項文字
                        c.Font = new Font("微軟正黑體", 10.5F, FontStyle.Regular);
                        c.Cursor = Cursors.Hand;
                    }
                }
            }

            // 3. 美化「計算總價」按鈕
            btnCalc.FlatStyle = FlatStyle.Flat;
            btnCalc.FlatAppearance.BorderSize = 0;
            btnCalc.BackColor = Color.FromArgb(198, 124, 78); // 拿鐵焦糖橘
            btnCalc.ForeColor = Color.White;
            btnCalc.Font = new Font("微軟正黑體", 12F, FontStyle.Bold);
            btnCalc.Cursor = Cursors.Hand;

            // 4. 美化結果區 lblTotal（小票收據卡片風）
            lblTotal.BackColor = Color.White;
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.ForeColor = Color.FromArgb(75, 50, 35); // 深可可色
            lblTotal.Font = new Font("微軟正黑體", 11.5F, FontStyle.Regular);
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
        }

        // --- 計算總價按鈕事件 ---
        private void btnCalc_Click(object sender, EventArgs e)
        {
            // 宣告變數：存放總價、杯型名稱、加料文字、甜度文字、冰塊文字
            int total = 0;
            string sizeText = "";
            string toppingsText = "";
            string sugarText = "";
            string iceText = "";

            // --- 1. 判斷杯型 ---
            if (rdoMedium.Checked == true)
            {
                total = 40;
                sizeText = "中杯";
            }
            else if (rdoLarge.Checked == true)
            {
                total = 50;
                sizeText = "大杯";
            }
            else
            {
                lblTotal.Text = "請先選擇杯型";
                return;
            }

            // --- 2. 判斷加料（獨立 if，可複選累加） ---
            if (chkPearl.Checked == true)
            {
                total = total + 10;
                toppingsText = toppingsText + "珍珠 ";
            }
            if (chkCoconut.Checked == true)
            {
                total = total + 10;
                toppingsText = toppingsText + "椰果 ";
            }
            if (chkPudding.Checked == true)
            {
                total = total + 15;
                toppingsText = toppingsText + "布丁 ";
            }

            if (toppingsText == "")
            {
                toppingsText = "無加料";
            }

            // --- 3. 判斷甜度 ---
            if (rdoSugarFull.Checked == true)
            {
                sugarText = "正常糖";
            }
            else if (rdoSugarHalf.Checked == true)
            {
                sugarText = "半糖";
            }
            else if (rdoSugarFree.Checked == true)
            {
                sugarText = "無糖";
            }
            else
            {
                sugarText = "未選甜度";
            }

            // --- 4. 判斷冰塊 ---
            if (rdoIceFull.Checked == true)
            {
                iceText = "正常冰";
            }
            else if (rdoIceLess.Checked == true)
            {
                iceText = "少冰";
            }
            else if (rdoIceFree.Checked == true)
            {
                iceText = "去冰";
            }
            else
            {
                iceText = "未選冰塊";
            }

            // --- 5. 把所有結果組合成明細，顯示在 lblTotal ---
            lblTotal.Text = "飲料明細：" + sizeText + " / " + sugarText + " / " + iceText
                          + "\n加料：" + toppingsText
                          + "\n總價：" + total + " 元";
        }

        private void btnCalc_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {

        }
    }
}