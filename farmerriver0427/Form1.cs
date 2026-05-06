namespace farmerriver0427
{
    public partial class Form1 : Form
    {
        private List<string> _leftList;
        private List<string> _rightList;
        public Form1()
        {
            InitializeComponent();
            CreatList();
            SetSelectionMode();
            ChangeData();
        }


        private void CreatList()
        {
            _leftList = new List<string>
            {
                "農夫","狼","羊","菜"
            };
            _rightList = new List<string>();
        }
        private void SetSelectionMode()//單選嗎??
        {
            listBox1.SelectionMode = SelectionMode.One;
            listBox2.SelectionMode = SelectionMode.One;
        }
        private void ChangeData()
        {
            listBox1.DataSource = null;
            listBox2.DataSource = null;
            listBox1.DataSource = _leftList;
            listBox2.DataSource = _rightList;
            CheckGame();
        }
        /*邏輯
        農夫一定要在船上，只能帶一個東西過河
        狼跟羊不能單獨在同一邊
        羊跟菜不能單獨在同一邊

        農夫用來判斷是哪邊

        遊戲失敗：
        羊跟狼單獨在一起
        羊跟菜單獨在一起

        遊戲成功：
        左邊清空
         */
        private void CheckGame()
        {
            if (_leftList.Count == 0)
            {
                MessageBox.Show("成功過河");
            }
            bool sheepleftside = _leftList.Contains("羊");
            bool wolfleftside = _leftList.Contains("狼");
            bool taileftside = _leftList.Contains("菜");
            bool farmerleftside = _leftList.Contains("農夫");

            if (farmerleftside)
            {
                if (!sheepleftside && !wolfleftside)
                {
                    MessageBox.Show("羊死了");
                    button1.Enabled = false;
                }
                else if (!taileftside && !sheepleftside)
                {
                    MessageBox.Show("蔬了");
                    button1.Enabled = false;
                }
            }
            else
            {
                if (sheepleftside && wolfleftside)
                {
                    MessageBox.Show("羊死了");
                    button1.Enabled = false;
                }
                else if (taileftside && sheepleftside)
                {
                    MessageBox.Show("蔬了");
                    button1.Enabled = false;
                }
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            bool farmerhere = _leftList.Contains("農夫");
            if (farmerhere)
            {
                string item = (string)listBox1.SelectedItem;
                _leftList.Remove(item);
                _rightList.Add(item);
                if (item != "農夫")
                {
                    _leftList.Remove("農夫");
                    _rightList.Add("農夫");
                }
                ChangeData();
            }
            else
            {
                string item = (string)listBox2.SelectedItem;
                _rightList.Remove(item);
                _leftList.Add(item);
                if (item != "農夫")
                {
                    _rightList.Remove("農夫");
                    _leftList.Add("農夫");
                }
                ChangeData();
            }
            //if (listBox1.SelectedItem != null)
            //{
            //    string item = (string)listBox1.SelectedItem;
            //    _leftList.Remove(item);
            //    _leftList.Remove("農夫");
            //    _rightList.Add(item);
            //    _rightList.Add("農夫");
            //    ChangeData();
            //}
            //else if (listBox2.SelectedItem != null)
            //{
            //    string item = (string)listBox2.SelectedItem;
            //    _rightList.Remove(item);
            //    _rightList.Remove("農夫");
            //    _leftList.Add(item);
            //    _leftList.Add("農夫");
            //    ChangeData();
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreatList();
            SetSelectionMode();
            ChangeData();
        }
    }
}
