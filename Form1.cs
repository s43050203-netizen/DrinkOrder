using System;//類似引入函式庫只是這個是字串、整數、數學計算
using System.Drawing;//引入顏色、字體
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); //初始化所有放在設計畫面上的元件
            ApplyTheme();// 簡單來說的話就是類似美術包的東西,不跟程式寫在一起是因為這樣方便改
            rdoMedium.Checked = false; // 強制取消中杯勾選
          
        }

        // --- 自動美化介面（不用自己慢慢改屬性） ---
        private void ApplyTheme()
        {
            // 1. 視窗整體底色、字體、鎖定最大化
            this.BackColor = Color.FromArgb(253, 248, 242); // 牛奶燕麥色
            this.Font = new Font("微軟正黑體", 10.5F, FontStyle.Regular);
            this.MaximizeBox = false;// 鎖定最大化能跟著頁面放大,但放大不會因為頁面放大然顏色還跟沒放大前一樣小
            this.StartPosition = FormStartPosition.CenterScreen; // 執行時自動出現在螢幕正中間

            // 2. 美化 4 個群組框與裡面的選項
            GroupBox[] groups = { groupBox1, groupBox2, groupBox3, groupBox4 };//四個東西塞在一個陣列裡
            foreach (GroupBox g in groups)//foreach是迴圈的意思,意思是說把陣列裡的東西一個一個拿出來,每個都暫時叫g
            {
                g.ForeColor = Color.FromArgb(120, 75, 45); // 變成g就變深焦糖色
                g.Font = new Font("微軟正黑體", 11F, FontStyle.Bold);

                foreach (Control c in g.Controls)//foreach是迴圈的意思,意思是說把陣列裡的東西一個一個拿出來,每個都暫時叫c
                {
                    if (c is RadioButton || c is CheckBox)//意思是說如果c是單選鈕或是勾選框的話就執行下面的程式碼
                    {
                        c.ForeColor = Color.FromArgb(60, 45, 35); // 深咖啡色選項文字
                        c.Font = new Font("微軟正黑體", 10.5F, FontStyle.Regular);
                        c.Cursor = Cursors.Hand;
                    }
                }
            }

            // 3. 美化「計算總價」按鈕
            btnCalc.FlatStyle = FlatStyle.Flat;//按鈕變成扁平化
            btnCalc.FlatAppearance.BorderSize = 0;//移除按鈕外圍的邊框線條,就是變0
            btnCalc.BackColor = Color.FromArgb(198, 124, 78); // 拿鐵焦糖橘
            btnCalc.ForeColor = Color.White;
            btnCalc.Font = new Font("微軟正黑體", 12F, FontStyle.Bold);
            btnCalc.Cursor = Cursors.Hand;//滑鼠移到按鈕上會變成手指圖案

            // 4. 美化結果區 lblTotal（小票收據卡片風）
            lblTotal.BackColor = Color.White;
            lblTotal.BorderStyle = BorderStyle.FixedSingle;//外圍加邊框線條
            lblTotal.ForeColor = Color.FromArgb(75, 50, 35); // 深可可色
            lblTotal.Font = new Font("微軟正黑體", 11.5F, FontStyle.Regular);
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;//文字置中
        }

        // --- 計算總價按鈕事件 ---
        private void btnCalc_Click(object sender, EventArgs e)
        {
            // 宣告變數：存放總價、杯型名稱、加料文字、甜度文字、冰塊文字
            int total = 0;//總價
            string sizeText = "";//存杯型sizeText 的盒子，規定它只能裝文字（string），目前裡面是空的（""）
            string toppingsText = "";
            string sugarText = "";
            string iceText = "";

            // --- 1. 判斷杯型 ---
            if (rdoMedium.Checked == true)//如果中杯被選到的話
            {
                total = 40;//總價變成40
                sizeText = "中杯";//杯型名稱變成"中杯"
            }
            else if (rdoLarge.Checked == true)//如果大杯被選到的話
            {
                total = 55;
                sizeText = "大杯";
            }
            else
            {
                lblTotal.Text = "請先選擇杯型";//如果都沒選到的話就顯示請先選擇杯型
                return;//都沒選到的話就顯示請先選擇杯型然後結束程式碼不往下執行
            }

            // --- 2. 判斷加料（獨立 if，可複選累加） ---

            if (checkBox1.Checked == true)//如果豆花被選到的話
            {
                total = total + 15;//總價變成總價+15
                toppingsText = toppingsText + "豆花 ";//文字變成加料 豆花
            }

            if (chkPearl.Checked == true)//如果珍珠被選到的話
            {
                total = total + 10;//總價變成總價+10
                toppingsText = toppingsText + "珍珠 ";//文字變成加料文字+珍珠
            }
            if (chkCoconut.Checked == true)
            {
                total = total + 10;
                toppingsText = toppingsText + "椰果 ";
            }
            if (chkPudding.Checked == true)
            {
                total = total + 20;
                toppingsText = toppingsText + "布丁 ";
            }

            if (toppingsText == "")//如果加料文字是空的話
            {
                toppingsText = "無加料";
            }

            // --- 3. 判斷甜度 ---
            if (rdoSugarFull.Checked == true)//如果正常糖被選到的話
            {
                sugarText = "正常糖";//甜度文字變成正常糖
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
                sugarText = "未選甜度";//如果都沒選到的話就顯示未選甜度
            }

            // --- 4. 判斷冰塊 ---
            if (rdoIceFull.Checked == true)//如果正常冰被選到的話
            {
                iceText = "正常冰";//冰塊文字變成正常冰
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
            lblTotal.Text = "飲料明細：" + sizeText + " / " + sugarText + " / " + iceText//杯型+甜度+冰塊
                          + "\n加料：" + toppingsText//把加料那些紀錄的印出來
                          + "\n總價：" + total + " 元";//文字 + 變數 + 文字像把它們黏在一起的感覺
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

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}