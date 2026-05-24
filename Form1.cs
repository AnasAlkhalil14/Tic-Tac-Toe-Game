using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        enum enTurn { ePlayer1,ePlayer2 ,eGameOver};
        enum enWinner { wPlayer1,wPlayer2 ,wDraw,wInProgress};

        struct stGameState
        {
            public  enTurn Turn;
            public enWinner Winner;
            public bool GameOver;
            public byte MatchCount;

        }
        stGameState GameState;
        

        void ChangeToWinColor(PictureBox pictureBox1,PictureBox pictureBox2,PictureBox pictureBox3)
        {
            pictureBox1.BackColor = Color.GreenYellow;
            pictureBox2.BackColor = Color.GreenYellow; pictureBox3.BackColor = Color.GreenYellow;


        }

        bool ChickWinner(PictureBox pictureBox1 ,PictureBox pictureBox2,PictureBox pictureBox3)
        {

           if ((pictureBox1.Tag.ToString() != "?") && (Convert.ToString(pictureBox1.Tag) == Convert.ToString(pictureBox2.Tag))
                && (Convert.ToString(pictureBox1.Tag) == Convert.ToString(pictureBox3.Tag)))
                {
                if(Convert.ToString(pictureBox1.Tag) =="x")
                    {
                    ChangeToWinColor(pictureBox1, pictureBox2, pictureBox3);
                    GameState.Winner = enWinner.wPlayer1;
                    lblWinner.Text = "Player 1"; lblTurn.Text = "Game Over";
                    MessageBox.Show("Winner is Player 1 by X", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                if (pictureBox1.Tag.ToString()=="o")
                    {
                    ChangeToWinColor(pictureBox1, pictureBox2, pictureBox3);
                    GameState.Winner = enWinner.wPlayer2;
                    lblWinner.Text = "Player 2"; lblTurn.Text = "Game Over";
                    MessageBox.Show("Winner is Player 2 by \'O\'", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);





                }
                GameState.GameOver = true;
                lblTurn.Text = "Game Over";
                
                return true;

                }



            return false;


        }

        bool ChickEndOfGame()
        {
            //if (GameState.MatchCount == 12)
            //{
            //    GameState.GameOver = true;
            //    lblTurn.Text = "Game Over";
            //    lblWinner.Text = "Draw";

            //    MessageBox.Show("Game over and the result is : Draw", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    return false;
            //}




            if (ChickWinner(pictureBox1, pictureBox2, pictureBox3))
            {
                return true;
            }

            if (ChickWinner(pictureBox5, pictureBox4, pictureBox6))
            {
                return true;
            }


            if (ChickWinner(pictureBox7, pictureBox8, pictureBox9))
            {
                return true;
            }

            if (ChickWinner(pictureBox1, pictureBox4, pictureBox7))
            {
                return true;
            }
            if (ChickWinner(pictureBox5, pictureBox2, pictureBox8))
            {
                return true;
            }


            if (ChickWinner(pictureBox3, pictureBox9, pictureBox6))
            {
                return true;
            }

            if (ChickWinner(pictureBox5, pictureBox1, pictureBox9))
            {
                return true;
            }

            if (ChickWinner(pictureBox5, pictureBox3, pictureBox7))
            {
                return true;
            }


            if (GameState.MatchCount == 9)
            {
                GameState.GameOver = true;
                lblTurn.Text = "Game Over";
                lblWinner.Text = "Draw";

                MessageBox.Show("Game over and the result is : Draw", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return true;
            }








            return false;
                
                

        }
     
        
        





        void ChangeImage(PictureBox picturebox)
        {


           



            if (GameState.GameOver )
            {
                MessageBox.Show("Game Over.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if(Convert.ToString(picturebox.Tag)=="x"|| (Convert.ToString(picturebox.Tag) == "o"))
            {
                MessageBox.Show("This card is already reserved .","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
           

            if(Convert.ToInt16(lblTurn.Tag)==1)
            {
                picturebox.Image = Resources.X;
               
                lblTurn.Tag = 2;
                lblTurn.Text = "Player 2";
                picturebox.Tag = "x";
                GameState.MatchCount++;
            }
            else
            {
                picturebox.Image = Resources.O;
                lblTurn.Tag = 1;
                lblTurn.Text = "Player 1";
                picturebox.Tag = "o";
                GameState.MatchCount++;
            }




            ChickEndOfGame();





        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {

            Color White = Color.BlanchedAlmond;
            Pen pen = new Pen(White);

            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;


            e.Graphics.DrawLine(pen, 650, 100, 650, 450);
            e.Graphics.DrawLine(pen, 450, 100, 450, 450);
            e.Graphics.DrawLine(pen, 270, 200, 830, 200);
            e.Graphics.DrawLine(pen, 270, 320, 830, 320);


        }


        private void pictureBox_Click(object sender, EventArgs e)
        {


            ChangeImage((PictureBox)sender);
        }

       

       

        private void label4_Click(object sender, EventArgs e)
        {

        }

        

       


        void ResetePictureBox(PictureBox pictureBox)
        {
            pictureBox.Image=Resources.question_mark_96;
            pictureBox.Tag = "?";
            pictureBox.BackColor= Color.White;
        }

        void ReseteGame()
        {
            //Resete Picture

            ResetePictureBox(pictureBox1); ResetePictureBox(pictureBox2);
            ResetePictureBox(pictureBox3); ResetePictureBox(pictureBox4);
            ResetePictureBox(pictureBox5); ResetePictureBox(pictureBox6);
            ResetePictureBox(pictureBox7); ResetePictureBox(pictureBox8); ResetePictureBox(pictureBox9);

            lblTurn.Tag = 1;lblTurn.Text = "Player 1";
            lblWinner.Text = "In Progress";
            GameState.MatchCount = 0;
            GameState.GameOver = false;



        }





        private void bRestartGame_Click(object sender, EventArgs e)
        {

            ReseteGame();



        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }
    }
}
