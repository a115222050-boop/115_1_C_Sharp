using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 計算按鈕點擊事件處理
            try
            {
                StreamReader inputFile;

                inputFile = File.OpenText("Sales.txt");

                decimal total=0; // 儲存總銷售額
                decimal sales; // 儲存每筆銷售額

                while (!inputFile.EndOfStream)
                {
                    if (decimal.TryParse(inputFile.ReadLine(), out sales))
                    {
                        total += sales;
                    }
                    else
                    {
                        MessageBox.Show("檔案中包含無效的銷售額。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        inputFile.Close();
                        return;
                    }
                }
            }
            catch (Exception)
            {
                        MessageBox.Show("發生錯誤");
            }
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }
    }
}
