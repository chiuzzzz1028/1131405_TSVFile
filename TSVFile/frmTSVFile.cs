using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TSVFile
{
    public partial class frmTSVFile : Form
    {
        /// <summary>
        /// 單字清單
        /// </summary>
        frmAbout about = new frmAbout();

        /// <summary>
        /// 單字清單
        /// </summary>
        WordCollection _WordList = new WordCollection();

        /// <summary>
        /// 更新 ListView 的內容
        /// </summary>
        private void UpdateListView()
        {
            lvwWord.BeginUpdate();
            // 清除 ListView 的所有項目
            lvwWord.Items.Clear();
            //暫停重繪
            // 將 WordCollection 物件中的資料載入到 ListView 中
            foreach (WordItem item in _WordList)
            {
                // 建立 ListViewItem 物件
                ListViewItem lvi = new ListViewItem(item.Word);
                lvi.SubItems.Add(item.Phonogram);
                lvi.SubItems.Add(item.SoundPath);
                lvi.SubItems.Add(item.Explain);
                // 將 ListViewItem 物件加入到 ListView 中
                lvwWord.Items.Add(lvi);
            }
            lvwWord.EndUpdate();  //重繪;
        }


        public frmTSVFile()
        {
            InitializeComponent();
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            about.ShowDialog(this);
        }

        private void tsmiOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "TSV files (*.tsv)|*.tsv|Text files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.Title = "開啟檔案";

            // 設定初始目錄為程式所在目錄
            ofd.InitialDirectory = Application.StartupPath;

            DialogResult dr = ofd.ShowDialog(this);

            if (dr == DialogResult.OK)
            {
                // 防呆：確認檔案是否存在
                if (!File.Exists(ofd.FileName))
                {
                    MessageBox.Show("找不到指定的檔案！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tsslMessage.Text = "找不到檔案";
                    return;
                }

                // 讀取檔案並且將每一行的資料放入字串陣列
                string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);

                // 防呆：確認檔案是否為空
                if (lines.Length == 0)
                {
                    MessageBox.Show("檔案內容是空的，請選擇有資料的檔案。", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tsslMessage.Text = "檔案內容是空的";
                    return;
                }

                // 將字串陣列的資料載入到 WordCollection 物件中
                _WordList.LoadFromStringArray(lines);

                // 防呆：確認是否成功載入資料
                if (_WordList.Count == 0)
                {
                    MessageBox.Show("沒有成功載入任何單字，請確認檔案格式是否正確。", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tsslMessage.Text = "載入失敗，請確認檔案格式";
                    return;
                }

                // 將 WordCollection 物件中的資料載入到 ListView 中
                UpdateListView();

                // 功能 1：顯示載入筆數
                tsslMessage.Text = $"成功載入 {_WordList.Count} 筆單字資料，檔案：{Path.GetFileName(ofd.FileName)}";

                MessageBox.Show($"成功載入 {_WordList.Count} 筆單字資料！", "載入完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsmiFile_Click(object sender, EventArgs e)
        {

        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTSVFile_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dr = MessageBox.Show("確定要離開嗎?", "離開",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.No)
            {
                e.Cancel = true; // 取消關閉
            }
        }

        private void frmTSVFile_Load(object sender, EventArgs e)
        {
            this.tsslMessage.Text = "請開啟檔案";
        }
    }
}
