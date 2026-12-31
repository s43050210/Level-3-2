using System.Diagnostics;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace WinFormsApp1
{

    public partial class Form1 : Form
    {
       
        int round = 1;          //目前是第幾回合

        int time1 = 0;          //第一回合反應時間
        int time2 = 0;          //第二回合反應時間

        int waitTime = 0;       //等待時間計數
        int reactionTime = 0;   //反應時間計數

        bool isGreen = false;   //PictureBox是否變綠色
        bool isPlaying = false; //遊戲是否正在進行

        bool early1 = false;    //第一回合是否太早點擊
        bool early2 = false;    //第二回合是否太早點擊

        bool finished = false;  //兩回合是否完成
        public Form1()
        {
            InitializeComponent();

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "第" + round + "回合：準備⋯";

            picTarget.BackColor = Color.Gray;

            isGreen = false;       //尚未變綠色
            isPlaying = true;      //開始遊戲

            waitTime = 0;          //等待時間歸零
            reactionTime = 0;      //反應時間歸零

            btnStart.Enabled = false;

            timerWait.Interval = 10; //每10毫秒執行一次
            timerWait.Start();       //開始計時
        }

        private void timerWait_Tick(object sender, EventArgs e)
        {
            //綠色還沒出現時
            if (isGreen == false)
            {
                waitTime = waitTime + 10; //累加等待時間

                //等待2秒
                if (waitTime >= 2000)
                {
                    picTarget.BackColor = Color.Green;

                    lblStatus.Text = "第" + round + "回合：點我！";

                    isGreen = true;       //標記已經變綠色
                    reactionTime = 0;     //反應時間歸零
                }
            }
            else
            {
                //綠色出現後開始累加反應時間
                reactionTime = reactionTime + 10;
            }
        }
        

        private void btnAgain_Click(object sender, EventArgs e)
        {
            round = 1;           //回到第一回合

            time1 = 0;           //清除第一次結果
            time2 = 0;           //清除第二次結果

            waitTime = 0;        //等待時間歸零
            reactionTime = 0;    //反應時間歸零

            early1 = false;      //清除第一次太早點擊紀錄
            early2 = false;      //清除第二次太早點擊紀錄

            isGreen = false;
            isPlaying = false;

            finished = false;

            picTarget.BackColor = Color.Gray;

            lblStatus.Text = "準備開始新的測試！";

            btnStart.Enabled = true;

            btnAgain.Enabled = false; //再次鎖定按鈕
        }

        private void picTarget_Click(object sender, EventArgs e)
        {
            // 如果遊戲還沒開始，不執行
            if (isPlaying == false)
            {
                return;
            }

            timerWait.Stop(); // 停止計時器

            // 如果綠色已經出現
            if (isGreen == true)
            {
                if (round == 1)
                {
                    time1 = reactionTime; // 記錄第一回合
                }
                else
                {
                    time2 = reactionTime; // 記錄第二回合
                }

                lblStatus.Text = "第" + round + "回合："
                    + reactionTime + " 毫秒";
            }
            else
            {
                // 綠色還沒出現就點擊
                lblStatus.Text = "太早了！";

                if (round == 1)
                {
                    early1 = true; // 記錄第一回合太早
                }
                else
                {
                    early2 = true; // 記錄第二回合太早
                }
            }

            picTarget.BackColor = Color.Gray;

            isGreen = false;
            isPlaying = false;

            // 第一回合結束
            if (round == 1)
            {
                round = 2;

                lblStatus.Text += "\n請按開始進行第二回合！";

                btnStart.Enabled = true;
            }
            else
            {
                // 第二回合結束
                finished = true;

                // 顯示第一回合結果
                if (early1 == true)
                {
                    lblStatus.Text = "第一回合：太早點擊！";
                }
                else
                {
                    lblStatus.Text = "第一回合：" + time1 + " 毫秒";
                }

                // 顯示第二回合結果
                if (early2 == true)
                {
                    lblStatus.Text += "\n第二回合：太早點擊！";
                }
                else
                {
                    lblStatus.Text += "\n第二回合：" + time2 + " 毫秒";
                }

                // 兩回合都正常才比較速度
                if (early1 == false && early2 == false)
                {
                    if (time1 < time2)
                    {
                        lblStatus.Text += "\n第一回合比較快！";
                    }
                    else if (time2 < time1)
                    {
                        lblStatus.Text += "\n第二回合比較快！";
                    }
                    else
                    {
                        lblStatus.Text += "\n兩次反應時間一樣快！";
                    }
                }

                btnStart.Enabled = false;

                btnAgain.Enabled = true; // 開放再測一次
            }
        }
        }
    }
